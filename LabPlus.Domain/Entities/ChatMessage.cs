using LabPlus.Domain.Common;
using LabPlus.Domain.Enums;

namespace LabPlus.Domain.Entities;


public class ChatMessage : BaseEntity
{
    public Guid SessionId { get; set; }
    public ChatSession Session { get; set; } = null!;

    public MessageRole Role { get; set; }                   // User / Bot
    public MessageKind Kind { get; set; } = MessageKind.Text;
    public string? Text { get; set; }                       // text, or the transcript for Voice
    public int? VoiceDurationSec { get; set; }              // audio itself is NOT stored

    // File messages (the file itself lives in the linked report/document)
    public string? FileName { get; set; }
    public long? FileSize { get; set; }
    public string? MimeType { get; set; }
    public Guid? MedicalReportId { get; set; }              // "discussed in"
    public MedicalReport? MedicalReport { get; set; }
    public Guid? PatientDocumentId { get; set; }
    public PatientDocument? PatientDocument { get; set; }

    // Result card: { header, rows:[{label,value,status}], note }
    public string? ResultPayload { get; set; }              // jsonb

    public MessageStatus Status { get; set; } = MessageStatus.Completed;
    public bool DisclaimerShown { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
