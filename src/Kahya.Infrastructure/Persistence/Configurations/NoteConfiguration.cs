using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Kahya.Domain.Entities;

namespace Kahya.Infrastructure.Persistence.Configurations;

public class NoteConfiguration : IEntityTypeConfiguration<Note>
{
    public void Configure(EntityTypeBuilder<Note> builder)
    {
        builder.ToTable("Notes");

        builder.HasKey(n => n.Id);

        builder.Property(n => n.Content)
            .IsRequired()
            .HasMaxLength(2000);

        builder.Property(n => n.ContactMethod)
            .HasMaxLength(50);

        builder.HasOne(n => n.Customer)
            .WithMany(c => c.CustomerNotes)
            .HasForeignKey(n => n.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(n => n.CreatedByUser)
            .WithMany(u => u.CreatedNotes)
            .HasForeignKey(n => n.CreatedByUserId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasQueryFilter(n => !n.IsDeleted);

        builder.HasIndex(n => n.CustomerId);
        builder.HasIndex(n => n.ContactDate);
    }
}
