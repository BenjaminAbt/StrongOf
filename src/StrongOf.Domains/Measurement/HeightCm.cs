// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.Measurement;

/// <summary>
/// Represents a strongly-typed height in centimeters.
/// </summary>
/// <remarks>
/// <para>
/// Valid values are in the range [<see cref="MinValue"/>, <see cref="MaxValue"/>] (0–300 cm).
/// </para>
/// </remarks>
/// <example>
/// <code>
/// HeightCm height = new(175m);
/// bool valid = height.IsValidRange(); // true
/// decimal meters = height.ToMeters(); // 1.75
/// </code>
/// </example>
[DebuggerDisplay("{Value} cm")]
[TypeConverter(typeof(StrongDecimalTypeConverter<HeightCm>))]
[StrongDecimal]
public sealed partial class HeightCm : IValidatable
{
    /// <summary>
    /// Minimum valid height in centimeters.
    /// </summary>
    public const decimal MinValue = 0m;

    /// <summary>
    /// Maximum valid height in centimeters.
    /// </summary>
    public const decimal MaxValue = 300m;

    /// <summary>
    /// Determines whether the value is within the valid range.
    /// </summary>
    /// <returns><see langword="true"/> if <see cref="IsValidRange"/> succeeds; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => IsValidRange();

    /// <summary>
    /// Determines whether the height is within the valid range [<see cref="MinValue"/>, <see cref="MaxValue"/>].
    /// </summary>
    /// <returns><see langword="true"/> if the value is between 0 and 300 cm inclusive; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidRange()
        => IsValidValue(Value);

    private static bool IsValidValue(decimal value)
        => value >= MinValue && value <= MaxValue;

    /// <summary>
    /// Converts the height to meters.
    /// </summary>
    /// <returns>The height value divided by 100.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public decimal ToMeters()
        => Value / 100m;

    /// <summary>
    /// Clamps the height to the valid range [<see cref="MinValue"/>, <see cref="MaxValue"/>].
    /// </summary>
    /// <returns>A new <see cref="HeightCm"/> whose value is within [0, 300].</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public HeightCm Clamp()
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
    public static bool TryCreate(decimal value, [NotNullWhen(true)] out HeightCm? result)
    {
        result = IsValidValue(value) ? new(value) : null;
        return result is not null;
    }
}
