using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Api.Entities;

namespace vrsss.Api.Data.Configurations;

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
        builder.Property(item => item.ResumeName).HasMaxLength(Resume.MaxNameLength);
        builder.Property(item => item.RoleTitle).HasMaxLength(200);
        builder.Property(item => item.StatusName).HasMaxLength(100);
        builder.Property(item => item.ExperienceYears).HasPrecision(4, 1);
        builder.Property(item => item.ExpectedCtc).HasMaxLength(50);
        builder.HasIndex(item => item.CreatedAt);
        builder.HasIndex(item => item.StatusName);
        builder.HasOne(item => item.Recruiter).WithMany().OnDelete(DeleteBehavior.SetNull);
        builder.HasMany(item => item.StatusChanges).WithOne()
            .HasForeignKey(change => change.JobApplicationId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(item => item.Candidate).WithMany().OnDelete(DeleteBehavior.SetNull);
        builder.HasOne(item => item.Resume).WithOne()
            .HasForeignKey<Resume>(resume => resume.JobApplicationId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(item => item.Job).WithMany().OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(item => item.City).WithMany().OnDelete(DeleteBehavior.Restrict);
    }
}
