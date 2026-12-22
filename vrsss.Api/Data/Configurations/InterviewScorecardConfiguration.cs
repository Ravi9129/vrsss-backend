using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Api.Entities;

namespace vrsss.Api.Data.Configurations;

public class InterviewScorecardConfiguration : IEntityTypeConfiguration<InterviewScorecard>
{
    public void Configure(EntityTypeBuilder<InterviewScorecard> builder)
    {
        builder.Property(scorecard => scorecard.ReviewerName).HasMaxLength(150);
        builder.Property(scorecard => scorecard.Comment).HasMaxLength(2000);
        builder.Property(scorecard => scorecard.Recommendation).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(scorecard => new { scorecard.InterviewId, scorecard.ReviewerId }).IsUnique();
        builder.HasOne(scorecard => scorecard.Interview).WithMany().OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(scorecard => scorecard.Reviewer).WithMany().OnDelete(DeleteBehavior.SetNull);
    }
}
