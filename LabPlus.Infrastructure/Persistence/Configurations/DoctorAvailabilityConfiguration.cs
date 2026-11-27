using LabPlus.Domain.Entities;
using LabPlus.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LabPlus.Infrastructure.Persistence.Configurations;

public class DoctorAvailabilityConfiguration : IEntityTypeConfiguration<DoctorAvailability>
{
    public void Configure(EntityTypeBuilder<DoctorAvailability> builder)
    {
        builder.ToTable("doctor_availability");
        builder.HasKey(x => x.Id);

        builder.HasOne(x => x.Doctor).WithMany(d => d.Availability)
               .HasForeignKey(x => x.DoctorId).OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => new { x.DoctorId, x.DayOfWeek, x.StartTime }).IsUnique();
    }
}
