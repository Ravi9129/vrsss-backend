using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using vrsss.Api.Entities;

namespace vrsss.Api.Data.Configurations;

public class ApplicationNoteConfiguration : IEntityTypeConfiguration<ApplicationNote>
{
    public void Configure(EntityTypeBuilder<ApplicationNote> builder)
    {
        builder.Property(note => note.Text).HasMaxLength(ApplicationNote.MaxTextLength);
        builder.Property(note => note.AuthorName).HasMaxLength(150);
        builder.HasOne<JobApplication>().WithMany()
            .HasForeignKey(note => note.JobApplicationId).OnDelete(DeleteBehavior.Cascade);
    }
}
