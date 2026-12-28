// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text.RegularExpressions;

namespace StrongOf.Domains.Software;

/// <summary>
/// Represents a strongly-typed semantic version string following SemVer 2.0.0.
/// </summary>
/// <remarks>
/// <para>
/// A valid SemVer string has the form <c>MAJOR.MINOR.PATCH[-pre][+build]</c>.
/// Use <see cref="IsValidFormat"/> to validate and <see cref="TryGetMajor"/> to extract the major version.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// SemVer version = new("2.1.0-beta.1");
/// bool valid = version.IsValidFormat(); // true
/// if (version.TryGetMajor(out int major))
/// {
///     // major == 2
/// }
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongStringTypeConverter<SemVer>))]
[StrongString]
public sealed partial class SemVer : IValidatable
{
    private const string Number = @"(?:0|[1-9][0-9]*)";

    // Within a prerelease, only purely numeric identifiers disallow leading zeros.
    private const string PrereleaseId = @"(?!0[0-9]+(?:[.+]|\z))[0-9A-Za-z-]+";

    [GeneratedRegex(@"\A" + Number + @"\." + Number + @"\." + Number +
        "(?:-" + PrereleaseId + @"(?:\." + PrereleaseId + @")*)?" +
        @"(?:\+[0-9A-Za-z-]+(?:\.[0-9A-Za-z-]+)*)?\z", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SemVerRegex();

    /// <summary>
    /// Determines whether the semantic version has a valid format.
    /// </summary>
    /// <returns><see langword="true"/> if the value matches the SemVer 2.0.0 pattern; otherwise, <see langword="false"/>.</returns>
    public bool IsValidFormat()
        => SemVerRegex().IsMatch(Value.AsSpan());

    /// <summary>
    /// Compares SemVer precedence, ignoring build metadata. Invalid unchecked inputs sort
    /// before valid versions and use ordinal ordering among themselves.
    /// </summary>
    public int ComparePrecedenceTo(SemVer other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return ComparePrecedence(Value, other.Value);
    }

    /// <summary>
    /// Orders by precedence, then by exact spelling so that distinct builds remain distinct
    /// in both sorted and hash-based collections.
    /// </summary>
    protected override int CompareValue(string other)
    {
        int order = ComparePrecedence(Value, other);
        return order != 0 ? order : string.CompareOrdinal(Value, other);
    }

    private static int ComparePrecedence(string left, string right)
    {
        bool leftValid = SemVerRegex().IsMatch(left.AsSpan());
        bool rightValid = SemVerRegex().IsMatch(right.AsSpan());
        if (!leftValid || !rightValid)
        {
            return leftValid == rightValid ? string.CompareOrdinal(left, right) : leftValid.CompareTo(rightValid);
        }

        ReadOnlySpan<char> a = left;
        ReadOnlySpan<char> b = right;
        a = Take(ref a, '+');
        b = Take(ref b, '+');
        ReadOnlySpan<char> coreA = Take(ref a, '-');
        ReadOnlySpan<char> coreB = Take(ref b, '-');
        while (!coreA.IsEmpty)
        {
            int order = CompareNumeric(Take(ref coreA, '.'), Take(ref coreB, '.'));
            if (order != 0)
            {
                return order;
            }
        }

        // A release outranks a prerelease. Within a prerelease a longer matching list wins.
        if (a.IsEmpty || b.IsEmpty)
        {
            return a.IsEmpty.CompareTo(b.IsEmpty);
        }

        while (!a.IsEmpty && !b.IsEmpty)
        {
            ReadOnlySpan<char> idA = Take(ref a, '.');
            ReadOnlySpan<char> idB = Take(ref b, '.');
            bool numericA = !idA.ContainsAnyExceptInRange('0', '9');
            bool numericB = !idB.ContainsAnyExceptInRange('0', '9');
            if (numericA != numericB)
            {
                return numericB.CompareTo(numericA);
            }

            int order = numericA ? CompareNumeric(idA, idB) : idA.SequenceCompareTo(idB);
            if (order != 0)
            {
                return order;
            }
        }

        return b.IsEmpty.CompareTo(a.IsEmpty);
    }

    // Valid numeric identifiers have no leading zeroes and can exceed any fixed integer size.
    private static int CompareNumeric(ReadOnlySpan<char> a, ReadOnlySpan<char> b)
        => a.Length == b.Length ? a.SequenceCompareTo(b) : a.Length.CompareTo(b.Length);

    private static ReadOnlySpan<char> Take(scoped ref ReadOnlySpan<char> remaining, char separator)
    {
        int end = remaining.IndexOf(separator);
        if (end < 0)
        {
            ReadOnlySpan<char> last = remaining;
            remaining = default;
            return last;
        }

        ReadOnlySpan<char> part = remaining[..end];
        remaining = remaining[(end + 1)..];
        return part;
    }

    /// <summary>
    /// Tries to read the major component without validating the remaining version string.
    /// </summary>
    /// <param name="major">When this method returns <see langword="true"/>, contains the major version number; otherwise, 0.</param>
    /// <returns><see langword="true"/> if the major component could be parsed; otherwise, <see langword="false"/>.</returns>
    public bool TryGetMajor(out int major)
    {
        ReadOnlySpan<char> component = Value.AsSpan();
        int dot = component.IndexOf('.');
        if (dot >= 0)
        {
            component = component[..dot];
        }

        // Even NumberStyles.None allows trailing NUL characters.
        major = 0;
        return component is not ['0', _, ..]
            && component is not [.., '\0']
            && int.TryParse(component, NumberStyles.None, CultureInfo.InvariantCulture, out major);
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
    public static bool TryCreate(string? value, [NotNullWhen(true)] out SemVer? result)
    {
        result = value is not null && SemVerRegex().IsMatch(value) ? new(value) : null;
        return result is not null;
    }
}
