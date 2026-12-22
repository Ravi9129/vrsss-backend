using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Api.Entities;

namespace vrsss.Api.Data.Configurations;

public class PasswordResetConfiguration : IEntityTypeConfiguration<PasswordReset>
{
    public void Configure(EntityTypeBuilder<PasswordReset> builder)
    {
        builder.Property(reset => reset.AccountType).HasConversion<string>().HasMaxLength(20);
        builder.Property(reset => reset.TokenHash).HasMaxLength(64);
        builder.HasIndex(reset => reset.TokenHash).IsUnique();
    }
}
