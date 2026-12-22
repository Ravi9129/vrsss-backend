using vrsss.Api.DTOs.ApplicationNotes;
using vrsss.Api.Entities;

namespace vrsss.Api.Interfaces.Factories;

public interface IApplicationNoteFactory
{
    ApplicationNote Create(AddApplicationNoteDto dto, int jobApplicationId, string authorName);
}
