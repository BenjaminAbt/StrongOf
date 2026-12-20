// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.Networking;

/// <summary>
/// Represents a strongly-typed MAC address.
/// </summary>
/// <remarks>
/// <para>
/// This type wraps a string value representing a MAC (Media Access Control) address.
/// Supports formats: 00:11:22:33:44:55, 00-11-22-33-44-55, 001122334455
/// </para>
/// <para>
/// Validation is syntactic and does not enforce vendor/OUI-specific rules.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// MacAddress mac = new("00:11:22:33:44:55");
/// bool isValid = mac.IsValidFormat();
/// string normalized = mac.GetNormalized();
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongStringTypeConverter<MacAddress>))]
[StrongString]
public sealed partial class MacAddress : IValidatable, IEquatable<MacAddress>
{
    private const int HexLength = 12;
    private const int FormattedLength = 17;

    /// <summary>
    /// Validates whether the MAC address has a valid format.
    /// </summary>
    /// <returns><c>true</c> if the MAC address format is valid; otherwise, <c>false</c>.</returns>
    /// <example>
    /// <code>
    /// MacAddress mac = new("00:11:22:33:44:55");
    /// bool isValid = mac.IsValidFormat(); // true
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => TryGetCanonical(Value, stackalloc char[HexLength]);

    /// <summary>
    /// Gets the MAC address in canonical upper-case colon-separated form (e.g. <c>00:1A:2B:3C:4D:5E</c>).
    /// </summary>
    /// <returns>The normalized address, an empty string for blank values, or the original value if it is not a MAC address.</returns>
    public string GetNormalized()
    {
        if (string.IsNullOrWhiteSpace(Value))
        {
            return string.Empty;
        }

        Span<char> hex = stackalloc char[HexLength];
        if (!TryGetCanonical(Value, hex))
        {
            return Value;
        }

        Span<char> formatted = stackalloc char[FormattedLength];
        for (int i = 0, j = 0; i < HexLength; i += 2)
        {
            if (i > 0)
            {
                formatted[j++] = ':';
            }

            formatted[j++] = hex[i];
            formatted[j++] = hex[i + 1];
        }

        return formatted.SequenceEqual(Value) ? Value : new string(formatted);
    }

    /// <summary>
    /// Gets the MAC address as 12 upper-case hex digits without separators.
    /// </summary>
    /// <returns>The address without separators.</returns>
    public string GetWithoutSeparators()
    {
        Span<char> hex = stackalloc char[HexLength];
        if (TryGetCanonical(Value, hex))
        {
            return hex.SequenceEqual(Value) ? Value : new string(hex);
        }

        return Value.Replace(":", string.Empty, StringComparison.Ordinal)
            .Replace("-", string.Empty, StringComparison.Ordinal)
            .ToUpperInvariant();
    }

    /// <summary>
    /// Determines whether this instance represents the same MAC address as <paramref name="other"/>.
    /// </summary>
    /// <param name="other">The value to compare with this instance.</param>
    /// <returns><see langword="true"/> if both represent the same address; otherwise, <see langword="false"/>.</returns>
    /// <remarks>
    /// Separators and letter case are ignored, so <c>00-1a-2b-3c-4d-5e</c>, <c>00:1A:2B:3C:4D:5E</c> and
    /// <c>001A2B3C4D5E</c> are equal. Values that are not MAC addresses compare case-insensitively.
    /// </remarks>
    public override bool Equals(MacAddress? other)
        => other is not null && (ReferenceEquals(this, other) || CompareValue(other.Value) == 0);

    /// <inheritdoc />
    protected override int CompareValue(string other)
    {
        Span<char> left = stackalloc char[HexLength];
        Span<char> right = stackalloc char[HexLength];
        bool leftIsMac = TryGetCanonical(Value, left);
        bool rightIsMac = TryGetCanonical(other, right);
        // Keep invalid inputs in a separate group so ordering remains transitive.
        if (leftIsMac != rightIsMac)
        {
            return leftIsMac ? -1 : 1;
        }

        return leftIsMac
            ? left.SequenceCompareTo(right)
            : string.Compare(Value, other, StringComparison.OrdinalIgnoreCase);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj)
        => obj is MacAddress other && Equals(other);

    /// <inheritdoc />
    /// <remarks>Hash code is computed from the canonical form to match <see cref="Equals(MacAddress?)"/>.</remarks>
    public override int GetHashCode()
    {
        Span<char> hex = stackalloc char[HexLength];
        return TryGetCanonical(Value, hex)
            ? string.GetHashCode(hex, StringComparison.Ordinal)
            : Value.GetHashCode(StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Determines whether two instances represent the same MAC address (see <see cref="Equals(MacAddress?)"/>).
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><see langword="true"/> if both are <see langword="null"/> or represent the same address; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(MacAddress? left, MacAddress? right)
        => left is null ? right is null : left.Equals(right);

    /// <summary>
    /// Determines whether two instances represent different MAC addresses (see <see cref="Equals(MacAddress?)"/>).
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><see langword="true"/> if the instances represent different addresses; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(MacAddress? left, MacAddress? right)
        => !(left == right);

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
    public static bool TryCreate(string? value, [NotNullWhen(true)] out MacAddress? result)
    {
        result = value is not null && TryGetCanonical(value, stackalloc char[HexLength]) ? new(value) : null;
        return result is not null;
    }

    /// <summary>
    /// Writes the 12 hex digits of <paramref name="value"/> upper-cased into <paramref name="destination"/>,
    /// skipping <c>:</c> and <c>-</c> separators.
    /// </summary>
    /// <returns><see langword="false"/> if the value does not consist of exactly 12 hex digits and separators.</returns>
    private static bool TryGetCanonical(ReadOnlySpan<char> value, Span<char> destination)
    {
        if (value.Length is not (HexLength or FormattedLength))
        {
            return false;
        }

        bool separated = value.Length == FormattedLength;
        if (separated && value[2] is not (':' or '-'))
        {
            return false;
        }

        for (int i = 0, j = 0; i < HexLength; i++)
        {
            if (separated && i > 0 && i % 2 == 0 && value[j++] != value[2])
            {
                return false;
            }

            char c = value[j++];
            if (!char.IsAsciiHexDigit(c))
            {
                return false;
            }

            destination[i] = char.ToUpperInvariant(c);
        }

        return true;
    }
}
