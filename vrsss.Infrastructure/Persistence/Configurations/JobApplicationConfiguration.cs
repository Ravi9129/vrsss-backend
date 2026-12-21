using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Domain.Entities;

namespace vrsss.Infrastructure.Persistence.Configurations;

public class JobApplicationConfiguration : IEntityTypeConfiguration<JobApplication>
{
    public void Configure(EntityTypeBuilder<JobApplication> builder)
    {
        builder.Property(item => item.FullName).HasMaxLength(150);
        builder.Property(item => item.Email).HasMaxLength(200);
        builder.Property(item => item.MobileNumber).HasMaxLength(10);
        builder.Property(item => item.PrimarySkills).HasMaxLength(1000);
        builder.Property(item => item.SecondarySkills).HasMaxLength(1000);
        builder.Property(item => item.HighestEducation).HasMaxLength(100);
        builder.Property(item => item.ResumeName).HasMaxLength(260);
        builder.Property(item => item.RoleTitle).HasMaxLength(200);
        builder.HasOne(item => item.Resume).WithOne()
            .HasForeignKey<Resume>(resume => resume.JobApplicationId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(item => item.Job).WithMany().OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(item => item.City).WithMany().OnDelete(DeleteBehavior.Restrict);
    }
}
