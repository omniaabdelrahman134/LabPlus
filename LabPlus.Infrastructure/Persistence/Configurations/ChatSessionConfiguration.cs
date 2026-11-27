using LabPlus.Domain.Entities;
using LabPlus.Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LabPlus.Infrastructure.Persistence.Configurations;

public class ChatSessionConfiguration : IEntityTypeConfiguration<ChatSession>
{
    public void Configure(EntityTypeBuilder<ChatSession> builder)
    {
        builder.ToTable("chat_sessions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(60);

        builder.HasOne(x => x.Patient).WithMany(p => p.ChatSessions)
               .HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => new { x.PatientId, x.UpdatedAt });
        builder.HasQueryFilter(x => !x.IsDeleted);   // "delete chat" = soft delete
    }
}
