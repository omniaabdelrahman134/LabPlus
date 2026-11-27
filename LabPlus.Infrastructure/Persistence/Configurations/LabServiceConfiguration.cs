using LabPlus.Domain.Entities;
using LabPlus.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LabPlus.Infrastructure.Persistence.Configurations;

public class LabServiceConfiguration : IEntityTypeConfiguration<LabService>
{
    public void Configure(EntityTypeBuilder<LabService> builder)
    {
        builder.ToTable("lab_services");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).IsRequired().HasMaxLength(100);
        builder.Property(x => x.Price).HasPrecision(18, 2);
        builder.Property(x => x.PrepInstructions).HasMaxLength(1000);

        builder.HasOne(x => x.Lab).WithMany(l => l.Services)
               .HasForeignKey(x => x.LabId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.LabId, x.Name }).IsUnique();
    }
}
