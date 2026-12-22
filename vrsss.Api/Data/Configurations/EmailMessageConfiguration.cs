using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Api.Entities;

namespace vrsss.Api.Data.Configurations;

public class EmailMessageConfiguration : IEntityTypeConfiguration<EmailMessage>
{
    public void Configure(EntityTypeBuilder<EmailMessage> builder)
    {
        builder.Property(email => email.ToEmail).HasMaxLength(200);
        builder.Property(email => email.Subject).HasMaxLength(300);
        builder.Property(email => email.LastError).HasMaxLength(500);
        builder.Property(email => email.Status).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(email => new { email.Status, email.NextAttemptAt });
    }
}
