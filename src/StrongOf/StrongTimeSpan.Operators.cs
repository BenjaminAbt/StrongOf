// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Runtime.CompilerServices;

namespace StrongOf;

public abstract partial class StrongTimeSpan<TStrong>
{
    /// <summary>
    /// Determines whether two <see cref="StrongTimeSpan{TStrong}"/> instances are equal.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(StrongTimeSpan<TStrong>? left, StrongTimeSpan<TStrong>? right)
    {
        if (left is null)
        {
            return right is null;
        }

        return right is not null && left.Value == right.Value;
    }

    /// <summary>
    /// Determines whether two <see cref="StrongTimeSpan{TStrong}"/> instances are not equal.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(StrongTimeSpan<TStrong>? left, StrongTimeSpan<TStrong>? right)
        => !(left == right);

    // Ordering treats null as smaller than any value, matching CompareTo (a missing duration sorts first).

    /// <summary>
    /// Determines whether the left instance is less than the right instance.
    /// <c>null</c> is less than any value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(StrongTimeSpan<TStrong>? left, StrongTimeSpan<TStrong>? right)
        => left is null ? right is not null : right is not null && left.Value < right.Value;

    /// <summary>
    /// Determines whether the left instance is greater than the right instance.
    /// Any value is greater than <c>null</c>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(StrongTimeSpan<TStrong>? left, StrongTimeSpan<TStrong>? right)
        => left is not null && (right is null || left.Value > right.Value);

    /// <summary>
    /// Determines whether the left instance is less than or equal to the right instance.
    /// <c>null</c> is less than any value.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(StrongTimeSpan<TStrong>? left, StrongTimeSpan<TStrong>? right)
        => !(left > right);

    /// <summary>
    /// Determines whether the left instance is greater than or equal to the right instance.
    /// Any value is greater than <c>null</c>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(StrongTimeSpan<TStrong>? left, StrongTimeSpan<TStrong>? right)
        => !(left < right);

    // Typed comparisons with the underlying TimeSpan value. They bind in preference to the
    // object-based overloads, so comparing with a plain value does not box.

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is equal to the specified <see cref="TimeSpan"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(StrongTimeSpan<TStrong>? strong, TimeSpan other)
        => strong is not null && strong.Value == other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is not equal to the specified <see cref="TimeSpan"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is <c>null</c> or its value is not equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(StrongTimeSpan<TStrong>? strong, TimeSpan other)
        => strong is null || strong.Value != other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is less than the specified <see cref="TimeSpan"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is less than <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(StrongTimeSpan<TStrong>? strong, TimeSpan other)
        => strong is not null && strong.Value < other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is greater than the specified <see cref="TimeSpan"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is greater than <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(StrongTimeSpan<TStrong>? strong, TimeSpan other)
        => strong is not null && strong.Value > other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is less than or equal to the specified <see cref="TimeSpan"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is less than or equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(StrongTimeSpan<TStrong>? strong, TimeSpan other)
        => strong is not null && strong.Value <= other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is greater than or equal to the specified <see cref="TimeSpan"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is greater than or equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(StrongTimeSpan<TStrong>? strong, TimeSpan other)
        => strong is not null && strong.Value >= other;
}
