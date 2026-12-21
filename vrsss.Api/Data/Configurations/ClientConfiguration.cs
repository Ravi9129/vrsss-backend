using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Api.Entities;

namespace vrsss.Api.Data.Configurations;

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.Property(client => client.Name).HasMaxLength(200);
        builder.Property(client => client.Industry).HasMaxLength(100);
        builder.Property(client => client.ContactPerson).HasMaxLength(150);
        builder.Property(client => client.Email).HasMaxLength(200);
        builder.Property(client => client.Phone).HasMaxLength(20);
        builder.Property(client => client.Website).HasMaxLength(200);
        builder.Property(client => client.Address).HasMaxLength(500);
        builder.Property(client => client.Notes).HasMaxLength(2000);
        builder.Property(client => client.Status).HasConversion<string>().HasMaxLength(20);
        builder.HasOne(client => client.City).WithMany().OnDelete(DeleteBehavior.Restrict);
    }
}
