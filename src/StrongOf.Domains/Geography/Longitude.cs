// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.Geography;

/// <summary>
/// Represents a strongly-typed longitude value in decimal degrees.
/// </summary>
/// <remarks>
/// <para>
/// Valid values are in the range [−180, +180].
/// Use <see cref="IsValidRange"/> to validate before use.
/// </para>
/// </remarks>
/// <example>
/// <code>
/// Longitude lon = new(13.405m);
/// bool valid = lon.IsValidRange(); // true
/// Longitude clamped = new Longitude(300m).Clamp(); // 180
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongDecimalTypeConverter<Longitude>))]
[StrongDecimal]
public sealed partial class Longitude : IValidatable
{
    /// <summary>
    /// Minimum valid longitude.
    /// </summary>
    public const decimal MinValue = -180m;

    /// <summary>
    /// Maximum valid longitude.
    /// </summary>
    public const decimal MaxValue = 180m;

    /// <summary>
    /// Validates whether the longitude is within the valid range [−180, +180].
    /// </summary>
    /// <returns><see langword="true"/> if the value is between −180 and +180 inclusive; otherwise, <see langword="false"/>.</returns>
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
    /// Clamps the longitude to the valid range [<see cref="MinValue"/>, <see cref="MaxValue"/>].
    /// </summary>
    /// <returns>A new <see cref="Longitude"/> whose value is within [−180, +180].</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Longitude Clamp()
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
    public static bool TryCreate(decimal value, [NotNullWhen(true)] out Longitude? result)
    {
        result = IsValidValue(value) ? new(value) : null;
        return result is not null;
    }
}
