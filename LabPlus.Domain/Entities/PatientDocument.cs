using LabPlus.Domain.Common;
using LabPlus.Domain.Enums;

namespace LabPlus.Domain.Entities;


public class PatientDocument : BaseEntity
{
    public Guid PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    public DocumentType DocType { get; set; }         // Xray / Skin
    public string FileUrl { get; set; } = null!;
    public string? AiAssessment { get; set; }
    public string? BasicGuidance { get; set; }
    public string? ConsultRecommendation { get; set; }
    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public bool IsShared { get; set; }
    public Guid? SharedAppointmentId { get; set; }
    public Appointment? SharedAppointment { get; set; }
}
