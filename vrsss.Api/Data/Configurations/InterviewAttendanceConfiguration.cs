using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Api.Entities;

namespace vrsss.Api.Data.Configurations;

public class InterviewAttendanceConfiguration : IEntityTypeConfiguration<InterviewAttendance>
{
    public void Configure(EntityTypeBuilder<InterviewAttendance> builder)
    {
        builder.Property(attendance => attendance.ParticipantName).HasMaxLength(100);
        builder.HasOne<Interview>().WithMany().HasForeignKey(attendance => attendance.InterviewId).OnDelete(DeleteBehavior.Cascade);
    }
}
