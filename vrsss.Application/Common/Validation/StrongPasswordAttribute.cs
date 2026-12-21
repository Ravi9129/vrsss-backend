using System.ComponentModel.DataAnnotations;

namespace vrsss.Application.Common.Validation;

/// <summary>8 to 100 characters with a letter and a number. An empty value passes; pair it with [Required].</summary>
[AttributeUsage(AttributeTargets.Parameter | AttributeTargets.Property)]
public class StrongPasswordAttribute : ValidationAttribute
{
    public StrongPasswordAttribute()
        : base("The password needs at least 8 characters, with a letter and a number.")
    {
    }

    public override bool IsValid(object? value) =>
        value is not string { Length: > 0 } password
        || (password.Length is >= 8 and <= 100 && password.Any(char.IsLetter) && password.Any(char.IsDigit));
}
