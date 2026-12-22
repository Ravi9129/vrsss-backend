using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Api.Entities;

namespace vrsss.Api.Data.Configurations;

public class OfferConfiguration : IEntityTypeConfiguration<Offer>
{
    public void Configure(EntityTypeBuilder<Offer> builder)
    {
        builder.Property(offer => offer.Ctc).HasMaxLength(100);
        builder.Property(offer => offer.Notes).HasMaxLength(2000);
        builder.Property(offer => offer.ResponseNote).HasMaxLength(1000);
        builder.Property(offer => offer.Status).HasConversion<string>().HasMaxLength(20);
        builder.HasOne(offer => offer.JobApplication).WithMany().OnDelete(DeleteBehavior.Cascade);
        // The database itself refuses a second running offer, even when two people save at the same moment.
        builder.HasIndex(offer => offer.JobApplicationId, "IX_Offers_OneRunning").IsUnique()
            .HasFilter("\"Status\" IN ('Sent', 'Accepted')");
    }
}
