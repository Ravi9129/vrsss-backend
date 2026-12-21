using System.ComponentModel.DataAnnotations;
using vrsss.Domain.Entities;

namespace vrsss.Application.DTOs;

public record SubmitEnquiryDto(
    [Required, MaxLength(150)] string FullName,
    [Required, EmailAddress, MaxLength(200)] string Email,
    [Required, RegularExpression(@"^\d{10}$", ErrorMessage = "Enter a 10-digit phone number.")] string Phone,
    [Required, MaxLength(200)] string Company,
    [Required, MaxLength(150)] string ServiceName,
    [Required, MaxLength(5000)] string EnquiryMsg,
    [MaxLength(200)] string? EnquirySubject,
    string? BotCheck);

public record EnquiryDto(
    int Id,
    string FullName,
    string Email,
    string Phone,
    string Company,
    string ServiceName,
    string EnquiryMsg,
    string EnquirySubject,
    DateTimeOffset SubmittedAt)
{
    public static EnquiryDto From(ContactEnquiry item) => new(
        item.Id,
        item.FullName,
        item.Email,
        item.Phone,
        item.Company,
        item.ServiceName,
        item.Message,
        item.Subject,
        item.CreatedAt);
}
