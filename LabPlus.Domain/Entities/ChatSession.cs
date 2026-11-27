using LabPlus.Domain.Common;
using LabPlus.Domain.Enums;

namespace LabPlus.Domain.Entities;


// One conversation in the patient chatbot (left "History" list)
public class ChatSession : BaseEntity
{
    public Guid PatientId { get; set; }
    public Patient Patient { get; set; } = null!;

    public string Title { get; set; } = string.Empty;       // first user message, trimmed
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }                     // deleting a chat hides messages only

    public ICollection<ChatMessage> Messages { get; set; } = new List<ChatMessage>();
}
