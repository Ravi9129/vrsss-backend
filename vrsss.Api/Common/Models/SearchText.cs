namespace vrsss.Api.Common.Models;

public static class SearchText
{
    /// <summary>Finds the text anywhere in a value. The wildcards of the database are searched as normal letters.</summary>
    public static string ToPattern(string text) =>
        $"%{text.Trim().Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_")}%";
}
