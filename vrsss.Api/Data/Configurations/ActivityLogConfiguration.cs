using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Api.Entities;

namespace vrsss.Api.Data.Configurations;

public class ActivityLogConfiguration : IEntityTypeConfiguration<ActivityLog>
{
    public void Configure(EntityTypeBuilder<ActivityLog> builder)
    {
        builder.Property(log => log.UserName).HasMaxLength(150);
        builder.Property(log => log.Subject).HasMaxLength(50);
        builder.Property(log => log.Title).HasMaxLength(200);
        builder.Property(log => log.Details).HasMaxLength(ActivityLog.MaxDetailsLength);
        builder.Property(log => log.Action).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(log => log.CreatedAt);
    }
}
