using LabPlus.Domain.Common;
using LabPlus.Domain.Enums;

namespace LabPlus.Domain.Entities;


// Messages of a Chat consultation between patient and doctor
public class ConsultationMessage : BaseEntity
{
    public Guid AppointmentId { get; set; }
    public Appointment Appointment { get; set; } = null!;

    public Guid SenderUserId { get; set; }            // patient or doctor (Identity user)
    public MessageKind Kind { get; set; } = MessageKind.Text;   // Text or Voice
    public string Text { get; set; } = null!;         // for Voice: the transcript
    public int? VoiceDurationSec { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public DateTime? ReadAt { get; set; }
}
