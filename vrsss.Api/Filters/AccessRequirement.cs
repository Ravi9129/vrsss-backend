using vrsss.Domain.Enums;

namespace vrsss.Api.Filters;

/// <summary>What an endpoint asks for. Without a page, only admins are allowed.</summary>
public record AccessRequirement(string? Page, AccessAction Action);
