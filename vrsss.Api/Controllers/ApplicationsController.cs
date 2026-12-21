using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using vrsss.Api.Extensions;
using vrsss.Api.Middleware;
using vrsss.Application.Common.Exceptions;
using vrsss.Application.Common.Models;
using vrsss.Application.DTOs;
using vrsss.Application.Interfaces.Services;
using vrsss.Domain.Entities;

namespace vrsss.Api.Controllers;

/// <summary>Fields of the Apply Job form on the website.</summary>
public class ApplicationForm
{
    /// <summary>Public job code; empty for a general application.</summary>
    public string? JobId { get; set; }
    [Required, MaxLength(150)] public string FullName { get; set; } = "";
    [Required, EmailAddress, MaxLength(200)] public string Email { get; set; } = "";
    [Required, RegularExpression(@"^\d{10}$", ErrorMessage = "Enter a 10-digit mobile number.")]
    public string MobileNumber { get; set; } = "";
    [Required, MaxLength(1000)] public string PrimarySkills { get; set; } = "";
    [MaxLength(1000)] public string? SecondarySkills { get; set; }
    [Required, MaxLength(100)] public string HighestEducation { get; set; } = "";
    public int CityId { get; set; }
    [Required(ErrorMessage = "Resume is required.")] public IFormFile Resume { get; set; } = null!;
    public string? BotCheck { get; set; }
}

[ApiController]
[Route("api/applications")]
public class ApplicationsController(IApplicationService applications) : ControllerBase
{
    private const int MaxResumeBytes = 5 * 1024 * 1024;

    [HttpGet]
    [RequireAccess(AdminPages.Candidates)]
    public async Task<ApiResponse> List(CancellationToken ct) => ApiResponse.Ok(await applications.ListAsync(ct));

    [HttpPost]
    [AllowAnonymous]
    [EnableRateLimiting(ApiServiceExtensions.PublicPostLimit)]
    [RequestSizeLimit(MaxResumeBytes + 1024 * 1024)]
    public async Task<ApiResponse> Submit([FromForm] ApplicationForm form, CancellationToken ct)
    {
        // People never see this field, so a value means a bot filled the form.
        if (!string.IsNullOrEmpty(form.BotCheck))
        {
            return ApiResponse.Ok();
        }

        if (form.Resume.Length is 0 or > MaxResumeBytes)
        {
            throw AppException.BadRequest("Resume must be smaller than 5 MB and not empty.");
        }

        await using var resume = form.Resume.OpenReadStream();
        await applications.SubmitAsync(new SubmitApplicationDto(
            form.JobId,
            form.FullName,
            form.Email,
            form.MobileNumber,
            form.PrimarySkills,
            form.SecondarySkills,
            form.HighestEducation,
            form.CityId,
            form.Resume.FileName,
            resume), ct);
        return ApiResponse.Ok();
    }
}
