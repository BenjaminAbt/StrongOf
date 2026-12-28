// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.Geography;

/// <summary>
/// Represents a strongly-typed latitude value in decimal degrees.
/// </summary>
/// <remarks>
/// <para>
/// Valid values are in the range [−90, +90].
/// Use <see cref="IsValidRange"/> to validate before use.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// Latitude lat = new(52.52m);
/// bool valid = lat.IsValidRange(); // true
/// Latitude clamped = new Latitude(200m).Clamp(); // 90
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongDecimalTypeConverter<Latitude>))]
[StrongDecimal]
public sealed partial class Latitude : IValidatable
{
    /// <summary>
    /// Minimum valid latitude.
    /// </summary>
    public const decimal MinValue = -90m;

    /// <summary>
    /// Maximum valid latitude.
    /// </summary>
    public const decimal MaxValue = 90m;

    /// <summary>
    /// Validates whether the latitude is within the valid range [−90, +90].
    /// </summary>
    /// <returns><see langword="true"/> if the value is between −90 and +90 inclusive; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => IsValidRange();

    /// <inheritdoc cref="IsValidFormat"/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidRange()
        => IsValidValue(Value);

    private static bool IsValidValue(decimal value)
        => value >= MinValue && value <= MaxValue;

    /// <summary>
    /// Clamps the latitude to the valid range [<see cref="MinValue"/>, <see cref="MaxValue"/>].
    /// </summary>
    /// <returns>A new <see cref="Latitude"/> whose value is within [−90, +90].</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Latitude Clamp()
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
    public static bool TryCreate(decimal value, [NotNullWhen(true)] out Latitude? result)
    {
        result = IsValidValue(value) ? new(value) : null;
        return result is not null;
    }
}
