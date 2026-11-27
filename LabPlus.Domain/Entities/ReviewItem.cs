using LabPlus.Domain.Common;
using LabPlus.Domain.Enums;

namespace LabPlus.Domain.Entities;


// Admin "Review queue": low-confidence OCR or a result reported incorrect by the patient.
// TargetType + TargetId point to the reviewed row (no FK, polymorphic).
public class ReviewItem : BaseEntity
{
    public Guid PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    public ReviewItemType Type { get; set; }
    public ReviewTargetType TargetType { get; set; }
    public Guid TargetId { get; set; }

    public string? Reason { get; set; }               // patient's reason, or system note
    public ReviewItemStatus Status { get; set; } = ReviewItemStatus.Open;
    public string? CorrectedValue { get; set; }       // admin correction
    public string? ResolutionNote { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }

    public Guid? ReviewedByAdminId { get; set; }
    public Admin? ReviewedByAdmin { get; set; }
}
