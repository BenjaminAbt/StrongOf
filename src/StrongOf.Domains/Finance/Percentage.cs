// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.Finance;

/// <summary>
/// Represents a strongly-typed percentage value (0-100).
/// </summary>
/// <remarks>
/// <para>
/// This type wraps a decimal value representing a percentage.
/// Values are expected to be in the range 0-100 (not 0-1).
/// </para>
/// </remarks>
/// <example>
/// <code>
/// Percentage percentage = new(75.5m);
/// decimal fraction = percentage.ToFraction(); // 0.755
/// </code>
/// </example>
[DebuggerDisplay("{Value}%")]
[TypeConverter(typeof(StrongDecimalTypeConverter<Percentage>))]
[StrongDecimal]
public sealed partial class Percentage : IValidatable
{
    /// <summary>
    /// The minimum valid percentage value.
    /// </summary>
    public const decimal MinValue = 0m;

    /// <summary>
    /// The maximum valid percentage value.
    /// </summary>
    public const decimal MaxValue = 100m;

    /// <summary>
    /// Creates a <see cref="Percentage"/> from a fraction value (0-1).
    /// </summary>
    /// <param name="fraction">The fraction value (0-1).</param>
    /// <returns>A new <see cref="Percentage"/> instance.</returns>
    /// <example>
    /// <code>
    /// Percentage percentage = Percentage.FromFraction(0.755m); // 75.5%
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static Percentage FromFraction(decimal fraction)
        => new(fraction * 100m);

    /// <summary>
    /// Determines whether the value is within the valid range.
    /// </summary>
    /// <returns><see langword="true"/> if <see cref="IsValidRange"/> succeeds; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => IsValidRange();

    /// <summary>
    /// Validates whether the percentage is within the valid range (0-100).
    /// </summary>
    /// <returns><c>true</c> if the percentage is within valid range; otherwise, <c>false</c>.</returns>
    /// <example>
    /// <code>
    /// Percentage valid = new(75.5m);
    /// bool isValid = valid.IsValidRange(); // true
    ///
    /// Percentage invalid = new(150m);
    /// bool isInvalid = invalid.IsValidRange(); // false
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidRange()
        => IsValidValue(Value);

    private static bool IsValidValue(decimal value)
        => value >= MinValue && value <= MaxValue;

    /// <summary>
    /// Converts the percentage to a fraction (0-1).
    /// </summary>
    /// <returns>The percentage as a fraction.</returns>
    /// <example>
    /// <code>
    /// Percentage percentage = new(75.5m);
    /// decimal fraction = percentage.ToFraction(); // 0.755
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public decimal ToFraction()
        => Value / 100m;

    /// <summary>
    /// Clamps the percentage to the valid range (0-100).
    /// </summary>
    /// <returns>A new <see cref="Percentage"/> clamped to the valid range.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Percentage Clamp()
        => IsValidRange() ? this : new(Math.Clamp(Value, MinValue, MaxValue));

    /// <summary>
    /// Tries to create a new instance if <paramref name="value"/> satisfies <see cref="IsValidFormat"/>.
    /// </summary>
    /// <param name="value">The value to validate and wrap.</param>
    /// <param name="result">
    /// When this method returns, contains the created instance if the value is valid;
    /// otherwise, <see langword="null"/>.
    /// </param>
    /// <returns><see langword="true"/> if the value passes <see cref="IsValidFormat"/>; otherwise, <see langword="false"/>.</returns>
    public static bool TryCreate(decimal value, [NotNullWhen(true)] out Percentage? result)
    {
        result = IsValidValue(value) ? new(value) : null;
        return result is not null;
    }
}
