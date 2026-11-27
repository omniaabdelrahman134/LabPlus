using LabPlus.Domain.Entities;
using LabPlus.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LabPlus.Infrastructure.Persistence.Configurations;

public class ChatMessageConfiguration : IEntityTypeConfiguration<ChatMessage>
{
    public void Configure(EntityTypeBuilder<ChatMessage> builder)
    {
        builder.ToTable("chat_messages", t =>
            t.HasCheckConstraint("ck_chat_message_attachment",
                "medical_report_id IS NULL OR patient_document_id IS NULL"));
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Text).HasColumnType("text");
        builder.Property(x => x.FileName).HasMaxLength(255);
        builder.Property(x => x.MimeType).HasMaxLength(100);
        builder.Property(x => x.ResultPayload).HasColumnType("jsonb");

        builder.HasOne(x => x.Session).WithMany(s => s.Messages)
               .HasForeignKey(x => x.SessionId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(x => x.MedicalReport).WithMany()
               .HasForeignKey(x => x.MedicalReportId).OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(x => x.PatientDocument).WithMany()
               .HasForeignKey(x => x.PatientDocumentId).OnDelete(DeleteBehavior.SetNull);

        builder.HasIndex(x => new { x.SessionId, x.CreatedAt });
        builder.HasQueryFilter(x => !x.Session.IsDeleted);
    }
}
