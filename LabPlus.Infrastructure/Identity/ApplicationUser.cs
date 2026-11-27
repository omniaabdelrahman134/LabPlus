using LabPlus.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace LabPlus.Infrastructure.Identity;

public class ApplicationUser : IdentityUser<Guid>
{
    public AccountStatus AccountStatus { get; set; } = AccountStatus.Active;
    public Language PreferredLanguage { get; set; } = Language.En;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
