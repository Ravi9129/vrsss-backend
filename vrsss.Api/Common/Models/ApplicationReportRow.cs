namespace vrsss.Api.Common.Models;

/// <summary>The few columns of an application that the reports count.</summary>
public record ApplicationReportRow(
    int? JobId, string JobTitle, string ClientName, int Openings, string StatusName, bool IsWithdrawn,
    DateTimeOffset CreatedAt, DateTimeOffset? StatusUpdatedAt);
