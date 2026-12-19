// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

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
    /// <summary>
    /// Regular expression pattern for validating MAC addresses.
    /// Supports: 00:11:22:33:44:55, 00-11-22-33-44-55, 001122334455
    /// </summary>
    [GeneratedRegex(@"\A(?:[0-9A-Fa-f]{2}(?<sep>[:-])(?:[0-9A-Fa-f]{2}\k<sep>){4}[0-9A-Fa-f]{2}|[0-9A-Fa-f]{12})\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex MacRegex();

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
        => !string.IsNullOrWhiteSpace(Value) && MacRegex().IsMatch(Value);

    /// <summary>
    /// Gets a normalized version of the MAC address (uppercase, colon-separated).
    /// </summary>
    /// <returns>The normalized MAC address in format 00:11:22:33:44:55.</returns>
    /// <example>
    /// <code>
    /// MacAddress mac = new("00-11-22-33-44-55");
    /// string normalized = mac.GetNormalized(); // "00:11:22:33:44:55"
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetNormalized()
    {
        if (string.IsNullOrWhiteSpace(Value))
        {
            return string.Empty;
        }

        // Remove accepted separators and canonicalize casing before reformatting.
        string clean = Value.Replace(":", string.Empty, StringComparison.Ordinal)
                           .Replace("-", string.Empty, StringComparison.Ordinal)
                           .ToUpperInvariant();

        if (clean.Length != 12)
        {
            return Value;
        }

        // string.Create avoids intermediate allocations compared to repeated concatenation
        // and keeps normalization efficient on bulk-processing paths.
        return string.Create(17, clean, (span, str) =>
        {
            int strIndex = 0;
            for (int i = 0; i < 17; i++)
            {
                if (i == 2 || i == 5 || i == 8 || i == 11 || i == 14)
                {
                    span[i] = ':';
                }
                else
                {
                    span[i] = str[strIndex++];
                }
            }
        });
    }

    /// <summary>
    /// Gets the MAC address without separators.
    /// </summary>
    /// <returns>The MAC address without separators.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string GetWithoutSeparators()
        => Value.Replace(":", string.Empty, StringComparison.Ordinal)
                .Replace("-", string.Empty, StringComparison.Ordinal)
                .ToUpperInvariant();

    /// <summary>
    /// Determines whether this instance equals the specified <paramref name="other"/> value.
    /// </summary>
    /// <param name="other">The value to compare with this instance.</param>
    /// <returns><see langword="true"/> if the values are equal; otherwise, <see langword="false"/>.</returns>
    /// <remarks>Comparison is case-insensitive because MacAddress is defined as case-insensitive by its specification.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public new bool Equals(MacAddress? other)
        => other is not null && string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj)
        => obj is MacAddress other && Equals(other);

    /// <inheritdoc />
    /// <remarks>Hash code is case-insensitive to match <see cref="Equals(MacAddress?)"/>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode()
        => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Determines whether two instances are equal using the same case-insensitive rules as <see cref="Equals(MacAddress?)"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><see langword="true"/> if both are <see langword="null"/> or represent the same value; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(MacAddress? left, MacAddress? right)
        => left is null ? right is null : left.Equals(right);

    /// <summary>
    /// Determines whether two instances are not equal using the same case-insensitive rules as <see cref="Equals(MacAddress?)"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><see langword="true"/> if the instances represent different values; otherwise, <see langword="false"/>.</returns>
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
        if (value is not null)
        {
            MacAddress candidate = new(value);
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
