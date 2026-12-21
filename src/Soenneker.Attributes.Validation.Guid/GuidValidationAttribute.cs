using System.ComponentModel.DataAnnotations;
using Soenneker.Extensions.String;

namespace Soenneker.Attributes.Validation.Guid;

/// <summary>
/// A validation attribute that ensures a nullable string is a valid, populated GUID. If the value is null, not a GUID, or all zeros GUID, fails validation
/// </summary>
public class GuidValidationAttribute : ValidationAttribute
{
    /// <summary>
    /// Builds the validation error message for the specified field.
    /// </summary>
    /// <param name="fieldName">Display name of the field that failed validation.</param>
    /// <returns>The text produced by get Error Message.</returns>
    public static string GetErrorMessage(string? fieldName)
    {
        if (fieldName == null)
            return "Field is not valid GUID";

        return $"Field \"{fieldName}\" is not valid GUID";
    }

    public override bool IsValid(object? value)
    {
        // Preserve dispatch to protected overrides on derived attributes.
        return GetType() == typeof(GuidValidationAttribute) ? IsPopulated(value) : base.IsValid(value);
    }

    private static bool IsPopulated(object? value) => value is string text && text.IsValidPopulatedGuid();

    protected override ValidationResult? IsValid(object? value, ValidationContext? validationContext)
    {
        return IsPopulated(value) ? ValidationResult.Success : new ValidationResult(GetErrorMessage(validationContext?.MemberName));
    }
}
