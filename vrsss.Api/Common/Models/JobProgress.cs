namespace vrsss.Api.Common.Models;

/// <summary>How many people applied for a job and how many of them were hired.</summary>
public record JobProgress(int JobId, int Applicants, int Hired);
