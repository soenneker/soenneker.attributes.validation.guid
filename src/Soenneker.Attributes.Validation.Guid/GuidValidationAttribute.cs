using System;
using System.ComponentModel.DataAnnotations;
using Soenneker.Extensions.String;

namespace Soenneker.Attributes.Validation.Guid;

/// <summary>
/// A validation attribute that ensures a nullable string is a valid, populated GUID. If the value is null, not a GUID, or all zeros GUID, fails validation
/// </summary>
public class GuidValidationAttribute : ValidationAttribute
{
    private const string _prefix = "Field \"";
    private const string _suffix = "\" is not valid GUID";

    // Bound retention to sixteen short messages. ValidationResult itself is mutable.
    private static readonly string?[] _messages = new string?[16];

    /// <summary>
    /// Builds the validation error message for the specified field.
    /// </summary>
    /// <param name="fieldName">Display name of the field that failed validation.</param>
    /// <returns>The text produced by get Error Message.</returns>
    public static string GetErrorMessage(string? fieldName)
    {
        if (fieldName == null)
            return "Field is not valid GUID";

        if (fieldName.Length > 128)
            return string.Concat(_prefix, fieldName, _suffix);

        int slot = (fieldName.Length ^ (fieldName.Length == 0 ? 0 : fieldName[0])) & (_messages.Length - 1);
        string? cached = System.Threading.Volatile.Read(ref _messages[slot]);
        // A collision only evicts an entry. Compare the full name before reusing a message.
        if (cached != null && cached.AsSpan(_prefix.Length, cached.Length - _prefix.Length - _suffix.Length).SequenceEqual(fieldName))
            return cached;

        string message = string.Concat(_prefix, fieldName, _suffix);
        System.Threading.Volatile.Write(ref _messages[slot], message);
        return message;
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
