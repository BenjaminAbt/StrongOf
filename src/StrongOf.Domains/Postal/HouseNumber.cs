// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace StrongOf.Domains.Postal;

/// <summary>
/// Represents a strongly-typed house number (e.g. <c>"12"</c>, <c>"12A"</c>, <c>"12/3"</c>).
/// </summary>
/// <remarks>
/// <para>
/// Valid house numbers consist of one or more digits optionally followed by a letter and/or a separated numeric suffix.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// HouseNumber hn = new("42A");
/// bool valid = hn.IsValidFormat();  // true
/// int numeric = hn.GetNumericPart(); // 42
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongStringTypeConverter<HouseNumber>))]
[StrongString]
public sealed partial class HouseNumber : IValidatable
{
    /// <summary>
    /// Regular expression for house numbers such as "12", "12A", "12/3".
    /// </summary>
    [GeneratedRegex(@"\A[0-9]+[A-Za-z]?(?:[-/][0-9]+)?\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex HouseNumberRegex();

    /// <summary>
    /// Determines whether the house number has a valid format.
    /// </summary>
    /// <returns><see langword="true"/> if the value matches the pattern (digits, optional letter, optional separator and digits); otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => !string.IsNullOrWhiteSpace(Value) && HouseNumberRegex().IsMatch(Value);

    /// <summary>
    /// Gets the numeric part of the house number.
    /// </summary>
    /// <returns>The leading integer portion of the house number, or 0 if the value does not start with a digit.</returns>
    /// <remarks>
    /// Only the leading numeric token is interpreted as the canonical house number. Suffixes
    /// like letters or sub-number separators are ignored on purpose.
    /// </remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public int GetNumericPart()
    {
        // Consume the initial contiguous ASCII digit block only (for example "12A" -> "12").
        ReadOnlySpan<char> chars = Value.AsSpan();
        int end = chars.IndexOfAnyExceptInRange('0', '9');
        ReadOnlySpan<char> digits = end < 0 ? chars : chars[..end];

        // Returning 0 for non-numeric prefixes (or values beyond int range) gives a stable fallback
        // for callers that do not pre-check format validity.
        return int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out int number) ? number : 0;
    }

    /// <summary>
    /// Tries to create a new instance if <paramref name="value"/> satisfies the format constraint.
    /// </summary>
    /// <param name="value">The input string to validate and wrap.</param>
    /// <param name="result">
    /// When this method returns, contains the created instance if the format is valid;
    /// otherwise, <see langword="null"/>.
    /// </param>
    /// <returns><see langword="true"/> if the value is non-null and passes <see cref="IsValidFormat"/>; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool TryCreate(string? value, [NotNullWhen(true)] out HouseNumber? result)
    {
        if (value is not null)
        {
            HouseNumber candidate = new(value);
            if (candidate.IsValidFormat())
            {
                result = candidate;
                return true;
            }
        }
        result = null;
        return false;
    }
}
