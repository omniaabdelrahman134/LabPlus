using LabPlus.Domain.Common;
using LabPlus.Domain.Enums;

namespace LabPlus.Domain.Entities;


public class Patient : BaseEntity
{
    public Guid UserId { get; set; }
    public string FullName { get; set; } = null!;
    public DateOnly? DateOfBirth { get; set; }
    public Gender? Gender { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Package (kept as in the ERD; a full Subscription entity comes later)
    public PackageStatus PackageStatus { get; set; } = PackageStatus.None;
    public DateOnly? NextTestDueDate { get; set; }

    // Reminder settings (Reminders page)
    public bool RemindersEnabled { get; set; } = true;          // email reminders
    public int ReminderFrequencyMonths { get; set; } = 1;       // 1, 2 or 3
    public bool InAppRemindersEnabled { get; set; } = true;
    public bool CriticalAlertsEnabled { get; set; } = true;
    public bool WeeklySummaryEnabled { get; set; }

    public ICollection<FollowUp> FollowUps { get; set; } = new List<FollowUp>();
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<MedicalReport> MedicalReports { get; set; } = new List<MedicalReport>();
    public ICollection<PatientDocument> Documents { get; set; } = new List<PatientDocument>();
    public ICollection<ChatSession> ChatSessions { get; set; } = new List<ChatSession>();
}
