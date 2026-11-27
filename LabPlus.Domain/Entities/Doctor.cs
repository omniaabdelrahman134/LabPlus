using LabPlus.Domain.Common;
using LabPlus.Domain.Enums;

namespace LabPlus.Domain.Entities;


public class Doctor : BaseEntity
{
    public Guid UserId { get; set; }
    public string FullName { get; set; } = null!;
    public string Specialty { get; set; } = null!;
    public int YearsOfExperience { get; set; }
    public string? Bio { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public string LicenseNo { get; set; } = null!;
    public string LicenseDocUrl { get; set; } = null!;
    public string? RejectionReason { get; set; }

    // Fee per consultation type; null = not offered
    public decimal? ChatFee { get; set; }
    public decimal? VideoFee { get; set; }

    // How long the doctor has to answer a request (6, 12 or 24) -> drives Appointment.ExpiresAt
    public int ResponseWindowHours { get; set; } = 24;

    public decimal AvgRating { get; set; }
    public int ReviewsCount { get; set; }

    public string? ClinicName { get; set; }
    public string? ClinicAddress { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }

    public Guid? ApprovedByAdminId { get; set; }
    public Admin? ApprovedByAdmin { get; set; }

    public ICollection<DoctorAvailability> Availability { get; set; } = new List<DoctorAvailability>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
