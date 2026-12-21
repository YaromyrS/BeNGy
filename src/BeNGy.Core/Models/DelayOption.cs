namespace BeNGy.Models;

/// <summary>
/// Represents a selectable auto-close delay option for the settings picker.
/// </summary>
public class DelayOption
{
    public int Value { get; }

    /// <summary>The speed with its milliseconds, as macOS and Linux list it: "Fast (200 ms)".</summary>
    public string Label { get; }

    /// <summary>
    /// The speed alone: "Fast". The Windows picker shows this (via ToString):
    /// its fixed width cut the full label in many languages, so the
    /// milliseconds go in the caption under the row title instead.
    /// </summary>
    public string Name { get; }

    public DelayOption(int value, string label, string name)
    {
        Value = value;
        Label = label;
        Name = name;
    }

    // The Windows picker shows ToString and compares with Equals.
    public override string ToString() => Name;

    public override bool Equals(object? obj) =>
        obj is DelayOption other && other.Value == Value;

    public override int GetHashCode() => Value.GetHashCode();
}
