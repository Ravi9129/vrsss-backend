using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Api.Entities;

namespace vrsss.Api.Data.Configurations;

public class CandidateResumeConfiguration : IEntityTypeConfiguration<CandidateResume>
{
    public void Configure(EntityTypeBuilder<CandidateResume> builder)
    {
        builder.Property(resume => resume.FileName).HasMaxLength(Resume.MaxNameLength);
        builder.HasIndex(resume => resume.CandidateId).IsUnique();
        builder.HasOne<Candidate>().WithMany().HasForeignKey(resume => resume.CandidateId).OnDelete(DeleteBehavior.Cascade);
    }
}
