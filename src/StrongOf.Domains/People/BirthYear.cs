// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace StrongOf.Domains.People;

/// <summary>
/// Represents a strongly-typed year of birth.
/// </summary>
/// <remarks>
/// <para>
/// Valid values are in the range [<see cref="MinYear"/>, <see cref="MaxYear"/>] (1900–2100).
/// </para>
/// </remarks>
/// <example>
/// <code>
/// BirthYear year = new(1990);
/// bool valid = year.IsValidRange(); // true
/// bool leap = year.IsLeapYear();    // false
/// </code>
/// </example>
[DebuggerDisplay("{Value}")]
[TypeConverter(typeof(StrongInt32TypeConverter<BirthYear>))]
[StrongInt32]
public sealed partial class BirthYear : IValidatable
{
    /// <summary>
    /// Minimum supported year.
    /// </summary>
    public const int MinYear = 1900;

    /// <summary>
    /// Maximum supported year.
    /// </summary>
    public const int MaxYear = 2100;

    /// <summary>
    /// Determines whether the value is within the valid range.
    /// </summary>
    /// <returns><see langword="true"/> if <see cref="IsValidRange"/> succeeds; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidFormat()
        => IsValidRange();

    /// <summary>
    /// Determines whether the year is within the supported range [<see cref="MinYear"/>, <see cref="MaxYear"/>].
    /// </summary>
    /// <returns><see langword="true"/> if the value is between 1900 and 2100 inclusive; otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsValidRange()
        => IsValidValue(Value);

    private static bool IsValidValue(int value)
        => value >= MinYear && value <= MaxYear;

    /// <summary>
    /// Determines whether the year is a leap year.
    /// </summary>
    /// <returns><see langword="true"/> if the year is divisible by 4 (with century rules); otherwise, <see langword="false"/>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool IsLeapYear()
        => DateTime.IsLeapYear(Value);

    /// <summary>
    /// Tries to create a new instance if <paramref name="value"/> satisfies <see cref="IsValidFormat"/>.
    /// </summary>
    /// <param name="value">The value to validate and wrap.</param>
    /// <param name="result">
    /// When this method returns, contains the created instance if the value is valid;
    /// otherwise, <see langword="null"/>.
    /// </param>
    /// <returns><see langword="true"/> if the value passes <see cref="IsValidFormat"/>; otherwise, <see langword="false"/>.</returns>
    public static bool TryCreate(int value, [NotNullWhen(true)] out BirthYear? result)
    {
        result = IsValidValue(value) ? new(value) : null;
        return result is not null;
    }
}
