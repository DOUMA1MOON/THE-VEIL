using System.Text.RegularExpressions;

namespace Game.Localization.Core;

public readonly record struct LocalizationKey
{
    public string Value { get; }

    public LocalizationKey(string value)
    {
        if (string.IsNullOrWhiteSpace(value) ||
            !Regex.IsMatch(value, "^[a-zA-Z0-9_.-]+$"))
        {
            throw new ArgumentException($"Invalid localization key: {value}");
        }

        Value = value;
    }

    public override string ToString() => Value;
}
