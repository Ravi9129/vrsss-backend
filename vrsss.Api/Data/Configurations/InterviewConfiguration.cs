using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Api.Entities;

namespace vrsss.Api.Data.Configurations;

public class InterviewConfiguration : IEntityTypeConfiguration<Interview>
{
    public void Configure(EntityTypeBuilder<Interview> builder)
    {
        builder.Property(interview => interview.Round).HasMaxLength(100);
        builder.Property(interview => interview.Mode).HasMaxLength(50);
        builder.Property(interview => interview.Interviewer).HasMaxLength(150);
        builder.Property(interview => interview.MeetingDetails).HasMaxLength(500);
        builder.Property(interview => interview.Feedback).HasMaxLength(2000);
        builder.Property(interview => interview.Status).HasConversion<string>().HasMaxLength(20);
        builder.HasIndex(interview => interview.ScheduledAt);
        builder.HasOne(interview => interview.JobApplication).WithMany().OnDelete(DeleteBehavior.Cascade);
    }
}
