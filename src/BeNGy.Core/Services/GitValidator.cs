using BeNGy.Models;
using BeNGy.Resources;
using BeNGy.Services.Interfaces;

namespace BeNGy.Services;

public class GitValidator : IGitValidator
{
    // Characters not allowed in git branch names
    private static readonly char[] InvalidChars = { ' ', '~', '^', ':', '?', '*', '[', '\\' };

    public ValidationResult Validate(string branchName)
    {
        if (string.IsNullOrWhiteSpace(branchName))
        {
            return ValidationResult.Invalid(Strings.Validation_Empty);
        }

        var errors = new List<string>();
        var invalidCharsFound = new List<char>();

        // Check for invalid characters
        foreach (var c in InvalidChars)
        {
            if (branchName.Contains(c))
            {
                invalidCharsFound.Add(c);
            }
        }

        if (invalidCharsFound.Count > 0)
        {
            var charList = string.Join(Strings.Validation_ListSeparator,
                invalidCharsFound.Select(c => c == ' ' ? Strings.Validation_Space : $"'{c}'"));
            errors.Add(string.Format(Strings.Validation_InvalidChars, charList));
        }

        // Check for consecutive dots
        if (branchName.Contains(".."))
        {
            errors.Add(Strings.Validation_ConsecutiveDots);
        }

        // Check for @{ sequence (reflog syntax).
        // Note: '@' alone is valid in git branch names (e.g. "user@email").
        // We add '@' to InvalidCharacters as a visual indicator — only the @{ *sequence* is invalid.
        if (branchName.Contains("@{"))
        {
            errors.Add(Strings.Validation_ReflogSequence);
            if (!invalidCharsFound.Contains('@'))
            {
                invalidCharsFound.Add('@');
            }
        }

        // Check for leading/trailing dots. Git wants no leading one in any part
        // between slashes: ".NET upgrade" would make "feature/.net-upgrade".
        if (branchName.StartsWith('.') || branchName.Contains("/.") || branchName.EndsWith('.'))
        {
            errors.Add(Strings.Validation_DotEdge);
        }

        // Check for leading/trailing slashes
        if (branchName.StartsWith('/') || branchName.EndsWith('/'))
        {
            errors.Add(Strings.Validation_SlashEdge);
        }

        // Check for consecutive slashes
        if (branchName.Contains("//"))
        {
            errors.Add(Strings.Validation_ConsecutiveSlashes);
        }

        // Check for .lock suffix, again in every part
        if (branchName.EndsWith(".lock") || branchName.Contains(".lock/"))
        {
            errors.Add(Strings.Validation_LockSuffix);
        }

        if (errors.Count > 0)
        {
            return ValidationResult.Invalid(errors, invalidCharsFound);
        }

        return ValidationResult.Valid();
    }
}
