using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Api.Entities;

namespace vrsss.Api.Data.Configurations;

public class SavedJobConfiguration : IEntityTypeConfiguration<SavedJob>
{
    public void Configure(EntityTypeBuilder<SavedJob> builder)
    {
        builder.HasIndex(saved => new { saved.CandidateId, saved.JobId }).IsUnique();
        builder.HasOne<Candidate>().WithMany().HasForeignKey(saved => saved.CandidateId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(saved => saved.Job).WithMany().OnDelete(DeleteBehavior.Cascade);
    }
}
