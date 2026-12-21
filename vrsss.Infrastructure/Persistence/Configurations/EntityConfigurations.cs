using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Domain.Entities;

namespace vrsss.Infrastructure.Persistence.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(user => user.FullName).HasMaxLength(150);
        builder.Property(user => user.Email).HasMaxLength(200);
        builder.HasIndex(user => user.Email).IsUnique();
        builder.Property(user => user.PasswordHash).HasMaxLength(200);
        builder.Property(user => user.Role).HasConversion<string>().HasMaxLength(20);
        builder.Property(user => user.Status).HasConversion<string>().HasMaxLength(20);
        builder.OwnsMany(user => user.PageAccess, access => access.ToJson());
    }
}

public class UserSessionConfiguration : IEntityTypeConfiguration<UserSession>
{
    public void Configure(EntityTypeBuilder<UserSession> builder)
    {
        builder.Property(session => session.TokenHash).HasMaxLength(64);
        builder.Property(session => session.PreviousTokenHash).HasMaxLength(64);
        builder.HasIndex(session => session.TokenHash).IsUnique();
        builder.HasIndex(session => session.PreviousTokenHash);
        builder.HasOne(session => session.User).WithMany().OnDelete(DeleteBehavior.Cascade);
    }
}

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.Property(city => city.Name).HasMaxLength(100);
        builder.HasIndex(city => city.Name).IsUnique();
    }
}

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

public class ContactEnquiryConfiguration : IEntityTypeConfiguration<ContactEnquiry>
{
    public void Configure(EntityTypeBuilder<ContactEnquiry> builder)
    {
        builder.Property(item => item.FullName).HasMaxLength(150);
        builder.Property(item => item.Email).HasMaxLength(200);
        builder.Property(item => item.Phone).HasMaxLength(10);
        builder.Property(item => item.Company).HasMaxLength(200);
        builder.Property(item => item.ServiceName).HasMaxLength(150);
        builder.Property(item => item.Subject).HasMaxLength(200);
        builder.Property(item => item.Message).HasMaxLength(5000);
    }
}
