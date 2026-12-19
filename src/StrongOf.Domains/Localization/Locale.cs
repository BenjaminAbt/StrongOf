// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace StrongOf.Domains.Localization;

/// <summary>
/// Represents a strongly-typed locale identifier (e.g. "en-US", "de-DE").
/// </summary>
/// <remarks>
/// <para>
/// Locales follow the IETF BCP 47 language tag format. Common examples: "en-US", "de-DE", "fr-FR", "zh-CN".
/// </para>
/// </remarks>
/// <example>
/// <code>
/// Locale locale = new("en-US");
/// bool isValid = locale.IsValidFormat();
/// CultureInfo? culture = locale.ToCultureInfo();
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongStringTypeConverter<Locale>))]
[StrongString]
public sealed partial class Locale : IValidatable, IEquatable<Locale>
{
    /// <summary>
    /// Regular expression pattern validating BCP 47 locale format.
    /// </summary>
    [GeneratedRegex(@"\A[a-zA-Z]{2,8}(?:-[a-zA-Z0-9]{2,8})*\z", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 500)]
    private static partial Regex LocaleRegex();

    /// <summary>
    /// Validates whether the locale has a valid BCP 47 format.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => !string.IsNullOrWhiteSpace(Value) && LocaleRegex().IsMatch(Value);

    /// <summary>
    /// Attempts to convert this locale to a <see cref="System.Globalization.CultureInfo"/> instance.
    /// </summary>
    /// <returns>The corresponding <see cref="System.Globalization.CultureInfo"/>, or <c>null</c> if invalid.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public System.Globalization.CultureInfo? ToCultureInfo()
    {
        try
        {
            return System.Globalization.CultureInfo.GetCultureInfo(Value);
        }
        catch (System.Globalization.CultureNotFoundException)
        {
            return null;
        }
    }

    /// <summary>
    /// Determines whether this instance equals the specified <paramref name="other"/> value.
    /// </summary>
    /// <param name="other">The value to compare with this instance.</param>
    /// <returns><see langword="true"/> if the values are equal; otherwise, <see langword="false"/>.</returns>
    /// <remarks>Comparison is case-insensitive because Locale is defined as case-insensitive by its specification.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(Locale? other)
        => other is not null && string.Equals(Value, other.Value, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    protected override int CompareValue(string other)
        => string.Compare(Value, other, StringComparison.OrdinalIgnoreCase);

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override bool Equals(object? obj)
        => obj is Locale other && Equals(other);

    /// <inheritdoc />
    /// <remarks>Hash code is case-insensitive to match <see cref="Equals(Locale?)"/>.</remarks>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public override int GetHashCode()
        => Value.GetHashCode(StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Determines whether two instances are equal using the same case-insensitive rules as <see cref="Equals(Locale?)"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><see langword="true"/> if both are <see langword="null"/> or represent the same value; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(Locale? left, Locale? right)
        => left is null ? right is null : left.Equals(right);

    /// <summary>
    /// Determines whether two instances are not equal using the same case-insensitive rules as <see cref="Equals(Locale?)"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><see langword="true"/> if the instances represent different values; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(Locale? left, Locale? right)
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
    public static bool TryCreate(string? value, [NotNullWhen(true)] out Locale? result)
    {
        if (value is not null)
        {
            Locale candidate = new(value);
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
