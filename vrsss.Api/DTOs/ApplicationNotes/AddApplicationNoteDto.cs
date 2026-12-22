using System.ComponentModel.DataAnnotations;
using vrsss.Api.Entities;

namespace vrsss.Api.DTOs.ApplicationNotes;

public class AddApplicationNoteDto
{
    [Required(ErrorMessage = "Write a note first.")]
    [MaxLength(ApplicationNote.MaxTextLength, ErrorMessage = "The note is too long.")]
    public string Text { get; set; } = "";
}
