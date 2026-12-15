using LabPlus.Domain.Common;
using LabPlus.Domain.Entities;
using LabPlus.Domain.Enums;
using LabPlus.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LabPlus.Infrastructure.Persistence.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(
        IServiceProvider services,
        string? adminEmail,
        string? adminPassword,
        string adminFullName)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        // 1) Roles
        foreach (var role in AppRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var created = await roleManager.CreateAsync(new IdentityRole<Guid> { Id = Guid.NewGuid(), Name = role });
                if (!created.Succeeded)
                    throw new InvalidOperationException($"Failed to create role {role}: " +
                        string.Join("; ", created.Errors.Select(e => e.Description)));
            }
        }

        // 2) First admin (skipped if no credentials are configured)
        if (string.IsNullOrWhiteSpace(adminEmail) || string.IsNullOrWhiteSpace(adminPassword))
            return;

        var admin = await userManager.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser
            {
                Id = Guid.NewGuid(),
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                AccountStatus = AccountStatus.Active,
                PreferredLanguage = Language.En
            };

            var result = await userManager.CreateAsync(admin, adminPassword);
            if (!result.Succeeded)
                throw new InvalidOperationException("Failed to seed admin user: " +
                    string.Join("; ", result.Errors.Select(e => e.Description)));
        }

        if (!await userManager.IsInRoleAsync(admin, AppRoles.Admin))
            await userManager.AddToRoleAsync(admin, AppRoles.Admin);

        // 3) Admin profile row (the "admins" table)
        if (!await db.Admins.AnyAsync(a => a.UserId == admin.Id))
        {
            db.Admins.Add(new Admin
            {
                UserId = admin.Id,
                FullName = adminFullName,
                PermissionLevel = PermissionLevel.SuperAdmin
            });
            await db.SaveChangesAsync();
        }
    }
}