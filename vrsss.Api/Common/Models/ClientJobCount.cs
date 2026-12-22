namespace vrsss.Api.Common.Models;

/// <summary>The open jobs of a client and the people they ask for.</summary>
public record ClientJobCount(int ClientId, int OpenJobs, int Openings);
