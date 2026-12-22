using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Api.Entities;

namespace vrsss.Api.Data.Configurations;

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
        builder.Property(item => item.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(item => item.TeamNote).HasMaxLength(2000);
    }
}
