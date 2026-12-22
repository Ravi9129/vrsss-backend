using System.ComponentModel.DataAnnotations;

namespace vrsss.Api.Common.Validation;

/// <summary>Refuses dates that can only be a mistake, such as the year 0001 or 9999. Empty is fine; use Required against that.</summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class UsualDateAttribute : ValidationAttribute
{
    private const int FirstYear = 2000;
    private const int LastYear = 2100;

    public UsualDateAttribute() : base("Choose a valid date.")
    {
    }

    public override bool IsValid(object? value) => value switch
    {
        DateOnly day => IsUsual(day.Year),
        DateTimeOffset time => IsUsual(time.Year),
        _ => true
    };

    private static bool IsUsual(int year) => year is >= FirstYear and <= LastYear;
}
