using System.ComponentModel.DataAnnotations;

namespace Frends.AmazonCloudWatch.PutLogEvents.Attributes;

/// <summary>
/// Validates that the value is empty or a time zone name recognized by the system.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
internal sealed class TimeZoneIdAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is not string id || string.IsNullOrWhiteSpace(id)) return ValidationResult.Success;
        if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out _)) return ValidationResult.Success;

        return new ValidationResult(
            $"Time zone '{id}' was not found on this system. Use an IANA name, for example Europe/Warsaw.",
            [validationContext.MemberName]);
    }
}
