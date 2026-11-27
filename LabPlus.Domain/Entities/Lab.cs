using LabPlus.Domain.Common;
using LabPlus.Domain.Enums;

namespace LabPlus.Domain.Entities;


public class Lab : BaseEntity
{
    public Guid UserId { get; set; }
    public string Name { get; set; } = null!;
    public LabType LabType { get; set; }
    public string? ProfilePhotoUrl { get; set; }
    public string City { get; set; } = null!;
    public string Address { get; set; } = null!;
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public TimeOnly? OpeningTime { get; set; }
    public TimeOnly? ClosingTime { get; set; }
    public bool OffersHomeSampling { get; set; }
    public string LicenseNo { get; set; } = null!;
    public string LicenseDocUrl { get; set; } = null!;
    public string? RejectionReason { get; set; }
    public decimal AvgRating { get; set; }
    public int ReviewsCount { get; set; }

    public Guid? ApprovedByAdminId { get; set; }
    public Admin? ApprovedByAdmin { get; set; }

    public ICollection<LabService> Services { get; set; } = new List<LabService>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<MedicalReport> MedicalReports { get; set; } = new List<MedicalReport>();
}
