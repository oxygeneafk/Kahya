using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Kahya.Domain.Entities;

namespace Kahya.Infrastructure.Persistence.Configurations;

public class ContractPeriodConfiguration : IEntityTypeConfiguration<ContractPeriod>
{
    public void Configure(EntityTypeBuilder<ContractPeriod> builder)
    {
        builder.ToTable("ContractPeriods");

        builder.HasKey(p => p.Id);

        builder.Property(p => p.Description)
            .HasMaxLength(500);

        builder.HasOne(p => p.Contract)
            .WithMany(c => c.Periods)
            .HasForeignKey(p => p.ContractId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasQueryFilter(p => !p.IsDeleted);

        builder.HasIndex(p => p.ContractId);
        builder.HasIndex(p => p.NextDueDate);
    }
}
