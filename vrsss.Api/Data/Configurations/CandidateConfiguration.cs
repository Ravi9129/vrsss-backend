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
        builder.Property(candidate => candidate.PrimarySkills).HasMaxLength(1000);
        builder.Property(candidate => candidate.SecondarySkills).HasMaxLength(1000);
        builder.Property(candidate => candidate.HighestEducation).HasMaxLength(100);
        builder.Property(candidate => candidate.ExpectedCtc).HasMaxLength(50);
        builder.Property(candidate => candidate.ExperienceYears).HasPrecision(4, 1);
        builder.HasOne(candidate => candidate.City).WithMany().OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(candidate => candidate.Email).IsUnique();
    }
}
