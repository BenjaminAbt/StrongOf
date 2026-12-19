// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.Finance;

/// <summary>
/// Represents a strongly-typed ISO 4217 currency code.
/// </summary>
/// <remarks>
/// <para>
/// This type wraps a string value representing a three-letter currency code (e.g., "USD", "EUR", "GBP").
/// </para>
/// </remarks>
/// <example>
/// <code>
/// CurrencyCode currency = new("USD");
/// bool isValid = currency.IsValidFormat();
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongStringTypeConverter<CurrencyCode>))]
[StrongString]
public sealed partial class CurrencyCode : IValidatable, IEquatable<CurrencyCode>
{
    /// <summary>
    /// The required length for a valid ISO 4217 currency code.
    /// </summary>
    public const int RequiredLength = 3;

    /// <summary>
    /// Validates whether the currency code has a valid format (exactly 3 uppercase letters).
    /// </summary>
    /// <returns><c>true</c> if the currency code format is valid; otherwise, <c>false</c>.</returns>
    /// <example>
    /// <code>
    /// CurrencyCode currency = new("USD");
    /// bool isValid = currency.IsValidFormat(); // true
    ///
    /// CurrencyCode invalid = new("US");
    /// bool isInvalid = invalid.IsValidFormat(); // false (wrong length)
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
    {
        if (string.IsNullOrWhiteSpace(Value) || Value.Length != RequiredLength)
        {
            return false;
        }

        return char.IsAsciiLetter(Value[0]) && char.IsAsciiLetter(Value[1]) && char.IsAsciiLetter(Value[2]);
    }

    /// <summary>
    /// Gets the currency code in uppercase format.
    /// </summary>
    /// <returns>The currency code in uppercase.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public string ToUpperCase()
        => Value.ToUpperInvariant();

    /// <summary>
    /// Determines whether this instance equals the specified <paramref name="other"/> value.
    /// </summary>
    /// <param name="other">The value to compare with this instance.</param>
    /// <returns><see langword="true"/> if the values are equal; otherwise, <see langword="false"/>.</returns>
    /// <remarks>Comparison is case-insensitive because CurrencyCode is defined as case-insensitive by its specification.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(CurrencyCode? other)
        => other is not null && string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    protected override int CompareValue(string other)
        => string.Compare(Value, other, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj)
        => obj is CurrencyCode other && Equals(other);

    /// <inheritdoc />
    /// <remarks>Hash code is case-insensitive to match <see cref="Equals(CurrencyCode?)"/>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode()
        => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Determines whether two instances are equal using the same case-insensitive rules as <see cref="Equals(CurrencyCode?)"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><see langword="true"/> if both are <see langword="null"/> or represent the same value; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(CurrencyCode? left, CurrencyCode? right)
        => left is null ? right is null : left.Equals(right);

    /// <summary>
    /// Determines whether two instances are not equal using the same case-insensitive rules as <see cref="Equals(CurrencyCode?)"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><see langword="true"/> if the instances represent different values; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(CurrencyCode? left, CurrencyCode? right)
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
    public static bool TryCreate(string? value, [NotNullWhen(true)] out CurrencyCode? result)
    {
        if (value is not null)
        {
            CurrencyCode candidate = new(value);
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
