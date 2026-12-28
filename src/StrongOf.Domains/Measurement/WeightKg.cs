// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.Measurement;

/// <summary>
/// Represents a strongly-typed weight in kilograms.
/// </summary>
/// <remarks>
/// <para>
/// Valid values are in the range [<see cref="MinValue"/>, <see cref="MaxValue"/>] (0–500 kg).
/// </para>
/// </remarks>
/// <example>
/// <code>
/// WeightKg weight = new(70m);
/// bool valid = weight.IsValidRange(); // true
/// decimal grams = weight.ToGrams(); // 70000
/// </code>
/// </example>
[DebuggerDisplay("{Value} kg")]
[TypeConverter(typeof(StrongDecimalTypeConverter<WeightKg>))]
[StrongDecimal]
public sealed partial class WeightKg : IValidatable
{
    /// <summary>
    /// Minimum valid weight in kilograms.
    /// </summary>
    public const decimal MinValue = 0m;

    /// <summary>
    /// Maximum valid weight in kilograms.
    /// </summary>
    public const decimal MaxValue = 500m;

    /// <summary>
    /// Determines whether the value is within the valid range.
    /// </summary>
    /// <returns><see langword="true"/> if <see cref="IsValidRange"/> succeeds; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => IsValidRange();

    /// <summary>
    /// Determines whether the weight is within the valid range [<see cref="MinValue"/>, <see cref="MaxValue"/>].
    /// </summary>
    /// <returns><see langword="true"/> if the value is between 0 and 500 kg inclusive; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidRange()
        => IsValidValue(Value);

    private static bool IsValidValue(decimal value)
        => value >= MinValue && value <= MaxValue;

    /// <summary>
    /// Converts the weight to grams.
    /// </summary>
    /// <returns>The weight value multiplied by 1000.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public decimal ToGrams()
        => Value * 1000m;

    /// <summary>
    /// Clamps the weight to the valid range [<see cref="MinValue"/>, <see cref="MaxValue"/>].
    /// </summary>
    /// <returns>A new <see cref="WeightKg"/> whose value is within [0, 500].</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public WeightKg Clamp()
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
    public static bool TryCreate(decimal value, [NotNullWhen(true)] out WeightKg? result)
    {
        result = IsValidValue(value) ? new(value) : null;
        return result is not null;
    }
}
