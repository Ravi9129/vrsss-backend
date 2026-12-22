using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Api.Entities;
using vrsss.Api.Enums;

namespace vrsss.Api.Data.Configurations;

public class JobMasterConfiguration : IEntityTypeConfiguration<JobMaster>
{
    public void Configure(EntityTypeBuilder<JobMaster> builder)
    {
        builder.Property(item => item.Kind).HasConversion<string>().HasMaxLength(20);
        builder.Property(item => item.Name).HasMaxLength(100);
        builder.Property(item => item.Outcome).HasConversion<string>().HasMaxLength(20).HasDefaultValue(ApplicationOutcome.InProgress);
        builder.HasIndex(item => new { item.Kind, item.Name }).IsUnique();
    }
}
