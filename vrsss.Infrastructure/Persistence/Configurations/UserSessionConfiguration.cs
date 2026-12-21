using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Domain.Entities;

namespace vrsss.Infrastructure.Persistence.Configurations;

public class UserSessionConfiguration : IEntityTypeConfiguration<UserSession>
{
    public void Configure(EntityTypeBuilder<UserSession> builder)
    {
        builder.Property(session => session.TokenHash).HasMaxLength(64);
        builder.Property(session => session.PreviousTokenHash).HasMaxLength(64);
        builder.HasIndex(session => session.TokenHash).IsUnique();
        builder.HasIndex(session => session.PreviousTokenHash);
        builder.HasOne(session => session.User).WithMany().OnDelete(DeleteBehavior.Cascade);
    }
}
