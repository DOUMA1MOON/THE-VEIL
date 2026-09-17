using System.Text.RegularExpressions;
using Game.Localization.Core;

namespace Game.Localization.Validation;

public static class LocalizationReferenceScanner
{
    private static readonly Regex Pattern = new(
        @"(?:LocalizationKey|LocalizedText)\(\s*""([a-zA-Z0-9_.-]+)""|(?:\.text|text)\(\s*""([a-zA-Z0-9_.-]+)""",
        RegexOptions.Compiled);

    public static IReadOnlySet<LocalizationKey> Scan(DirectoryInfo root)
    {
        if (!root.Exists) return new HashSet<LocalizationKey>();

        return root.EnumerateFiles("*.cs", SearchOption.AllDirectories)
            .SelectMany(file =>
            {
                var text = File.ReadAllText(file.FullName);
                return Pattern.Matches(text).Select(match =>
                    new LocalizationKey(match.Groups[1].Success ? match.Groups[1].Value : match.Groups[2].Value));
            })
            .ToHashSet();
    }
}
