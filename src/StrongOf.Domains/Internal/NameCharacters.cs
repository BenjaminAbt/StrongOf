// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Globalization;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.Internal;

/// <summary>
/// Shared character rules for personal and place names.
/// </summary>
internal static class NameCharacters
{
    /// <summary>
    /// Determines whether <paramref name="value"/> is non-blank and contains only name characters.
    /// </summary>
    /// <param name="value">The name to check.</param>
    /// <returns><see langword="true"/> if every character is allowed in a name; otherwise, <see langword="false"/>.</returns>
    public static bool IsValid(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        foreach (char c in value)
        {
            if (!IsNameChar(c))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>
    /// Letters, combining marks (decomposed accents such as "e\u0301"), space, hyphen and the ASCII and
    /// typographic apostrophes ("O'Brien", "O\u2019Brien", which mobile keyboards insert by default).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static bool IsNameChar(char c)
        => char.IsLetter(c)
            || c is ' ' or '-' or '\'' or '\u2019'
            || CharUnicodeInfo.GetUnicodeCategory(c) is UnicodeCategory.NonSpacingMark or UnicodeCategory.SpacingCombiningMark;

    /// <summary>
    /// Returns <paramref name="value"/> with the first character upper-cased and the rest lower-cased
    /// (invariant culture), allocating only the result string.
    /// </summary>
    /// <param name="value">The value to convert.</param>
    /// <returns>The title-cased value, or <paramref name="value"/> itself if it is blank.</returns>
    public static string ToTitleCase(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return value;
        }

        return string.Create(value.Length, value, static (destination, source) =>
        {
            destination[0] = char.ToUpperInvariant(source[0]);
            source.AsSpan(1).ToLowerInvariant(destination[1..]);
        });
    }
}
