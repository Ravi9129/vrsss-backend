using vrsss.Api.DTOs.ApplicationNotes;
using vrsss.Api.Entities;
using vrsss.Api.Interfaces.Factories;

namespace vrsss.Api.Factories;

public class ApplicationNoteFactory : IApplicationNoteFactory
{
    public ApplicationNote Create(AddApplicationNoteDto dto, int jobApplicationId, string authorName) => new()
    {
        JobApplicationId = jobApplicationId,
        Text = dto.Text.Trim(),
        AuthorName = authorName
    };
}
