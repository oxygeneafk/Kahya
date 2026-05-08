using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Kahya.Domain.Entities;

namespace Kahya.Infrastructure.Persistence.Configurations;

public class TaskItemConfiguration : IEntityTypeConfiguration<TaskItem>
{
    public void Configure(EntityTypeBuilder<TaskItem> builder)
    {
        builder.ToTable("Tasks");

        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title)
            .IsRequired()
            .HasMaxLength(300);

        builder.Property(t => t.Description)
            .HasMaxLength(2000);

        builder.HasOne(t => t.Contract)
            .WithMany(c => c.Tasks)
            .HasForeignKey(t => t.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.ContractPeriod)
            .WithMany(p => p.Tasks)
            .HasForeignKey(t => t.ContractPeriodId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(t => t.AssignedUser)
            .WithMany(u => u.AssignedTasks)
            .HasForeignKey(t => t.AssignedUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasQueryFilter(t => !t.IsDeleted);

        builder.HasIndex(t => t.ContractId);
        builder.HasIndex(t => t.AssignedUserId);
        builder.HasIndex(t => t.Status);
        builder.HasIndex(t => t.DueDate);
    }
}
