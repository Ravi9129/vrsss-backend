using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Api.Entities;

namespace vrsss.Api.Data.Configurations;

public class CandidateConfiguration : IEntityTypeConfiguration<Candidate>
{
    public void Configure(EntityTypeBuilder<Candidate> builder)
    {
        builder.Property(candidate => candidate.FullName).HasMaxLength(150);
        builder.Property(candidate => candidate.Email).HasMaxLength(200);
        builder.Property(candidate => candidate.MobileNumber).HasMaxLength(10);
        builder.Property(candidate => candidate.Password).HasMaxLength(200);
        builder.HasIndex(candidate => candidate.Email).IsUnique();
    }
}
