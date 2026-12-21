using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Domain.Entities;

namespace vrsss.Infrastructure.Persistence.Configurations;

public class JobConfiguration : IEntityTypeConfiguration<Job>
{
    public void Configure(EntityTypeBuilder<Job> builder)
    {
        builder.Property(job => job.Title).HasMaxLength(200);
        builder.Property(job => job.Department).HasMaxLength(150);
        builder.Property(job => job.EmploymentType).HasMaxLength(50);
        builder.Property(job => job.Skills).HasMaxLength(1000);
        builder.Property(job => job.WorkMode).HasMaxLength(50);
        builder.Property(job => job.Experience).HasMaxLength(50);
        builder.Property(job => job.Salary).HasMaxLength(100);
        builder.HasOne(job => job.City).WithMany().OnDelete(DeleteBehavior.Restrict);
    }
}
