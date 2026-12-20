// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Runtime.CompilerServices;

namespace StrongOf;

public abstract partial class StrongInt64<TStrong>
{
    /// <summary>
    /// Determines whether two specified instances of StrongInt64 are equal.
    /// </summary>
    /// <param name="strong">The first instance to compare.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>True if strong and value represent the same Int64; otherwise, false.</returns>
    public static bool operator ==(StrongInt64<TStrong>? strong, object? other)
    {
        if (strong is null)
        {
            return other is null;
        }

        if (other is int intValue)
        {
            return strong.Value == intValue;
        }

        if (other is long longValue)
        {
            return strong.Value == longValue;
        }

        if (other is StrongInt64<TStrong> otherStrong)
        {
            return strong.Value == otherStrong.Value;
        }

        if (other is uint uintValue)
        {
            return strong.Value == uintValue;
        }

        if (other is double doubleValue)
        {
            return strong.Value == doubleValue;
        }

        if (other is decimal decimalValue)
        {
            return strong.Value == decimalValue;
        }

        return false;
    }

    /// <summary>
    /// Determines whether two specified instances of StrongInt64 are not equal.
    /// </summary>
    /// <param name="strong">The first instance to compare.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>True if strong and other do not represent the same Int64; otherwise, false.</returns>
    public static bool operator !=(StrongInt64<TStrong>? strong, object? other)
    {
        return (strong == other) is false;
    }

    /// <summary>
    /// Determines whether the value of the current StrongInt64 object is less than the value of a specified object.
    /// </summary>
    /// <param name="strong">The current instance.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>True if the value of the current StrongInt64 object is less than the value of other; otherwise, false.</returns>
    public static bool operator <(StrongInt64<TStrong>? strong, object? other)
    {
        if (strong is null)
        {
            return false;
        }

        if (other is int intValue)
        {
            return strong.Value < intValue;
        }

        if (other is long longValue)
        {
            return strong.Value < longValue;
        }

        if (other is StrongInt64<TStrong> otherStrong)
        {
            return strong.Value < otherStrong.Value;
        }

        if (other is uint uintValue)
        {
            return strong.Value < uintValue;
        }

        if (other is double doubleValue)
        {
            return strong.Value < doubleValue;
        }

        if (other is decimal decimalValue)
        {
            return strong.Value < decimalValue;
        }

        return false;
    }

    /// <summary>
    /// Determines whether the value of the current StrongInt64 object is greater than the value of a specified object.
    /// </summary>
    /// <param name="strong">The current instance.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>True if the value of the current StrongInt64 object is greater than the value of other; otherwise, false.</returns>
    public static bool operator >(StrongInt64<TStrong>? strong, object? other)
    {
        if (strong is null)
        {
            return false;
        }

        if (other is int intValue)
        {
            return strong.Value > intValue;
        }

        if (other is long longValue)
        {
            return strong.Value > longValue;
        }

        if (other is StrongInt64<TStrong> otherStrong)
        {
            return strong.Value > otherStrong.Value;
        }

        if (other is uint uintValue)
        {
            return strong.Value > uintValue;
        }

        if (other is double doubleValue)
        {
            return strong.Value > doubleValue;
        }

        if (other is decimal decimalValue)
        {
            return strong.Value > decimalValue;
        }

        return false;
    }

    /// <summary>
    /// Determines whether the value of the current StrongInt64 object is less than or equal to the value of a specified object.
    /// </summary>
    /// <param name="strong">The current instance.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>True if the value of the current StrongInt64 object is less than or equal to the value of other; otherwise, false.</returns>
    public static bool operator <=(StrongInt64<TStrong>? strong, object? other)
    {
        if (strong is null)
        {
            return other is null;
        }

        if (other is int intValue)
        {
            return strong.Value <= intValue;
        }

        if (other is long longValue)
        {
            return strong.Value <= longValue;
        }

        if (other is StrongInt64<TStrong> otherStrong)
        {
            return strong.Value <= otherStrong.Value;
        }

        if (other is uint uintValue)
        {
            return strong.Value <= uintValue;
        }

        if (other is double doubleValue)
        {
            return strong.Value <= doubleValue;
        }

        if (other is decimal decimalValue)
        {
            return strong.Value <= decimalValue;
        }

        return false;
    }

    /// <summary>
    /// Determines whether the value of the current StrongInt64 object is greater than or equal to the value of a specified object.
    /// </summary>
    /// <param name="strong">The current instance.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>True if the value of the current StrongInt64 object is greater than or equal to the value of other; otherwise, false.</returns>
    public static bool operator >=(StrongInt64<TStrong>? strong, object? other)
    {
        if (strong is null)
        {
            return other is null;
        }

        if (other is int intValue)
        {
            return strong.Value >= intValue;
        }

        if (other is long longValue)
        {
            return strong.Value >= longValue;
        }

        if (other is StrongInt64<TStrong> otherStrong)
        {
            return strong.Value >= otherStrong.Value;
        }

        if (other is uint uintValue)
        {
            return strong.Value >= uintValue;
        }

        if (other is double doubleValue)
        {
            return strong.Value >= doubleValue;
        }

        if (other is decimal decimalValue)
        {
            return strong.Value >= decimalValue;
        }

        return false;
    }

    // Typed comparisons between two instances of the same strong type. Without them, comparing two
    // strong values binds to the object-based overloads and runs a chain of type checks.
    // A null operand compares unequal to any value; two null operands are equal.

    /// <summary>
    /// Determines whether two <see cref="StrongInt64{TStrong}"/> instances represent the same value.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if both are <c>null</c> or both represent the same value; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(StrongInt64<TStrong>? left, StrongInt64<TStrong>? right)
        => left is null ? right is null : right is not null && left.Value == right.Value;

    /// <summary>
    /// Determines whether two <see cref="StrongInt64{TStrong}"/> instances do not represent the same value.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if exactly one is <c>null</c> or they represent different values; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(StrongInt64<TStrong>? left, StrongInt64<TStrong>? right)
        => !(left == right);

    /// <summary>
    /// Determines whether the value of <paramref name="left"/> is less than the value of <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if neither is <c>null</c> and the left value is less than the right value; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(StrongInt64<TStrong>? left, StrongInt64<TStrong>? right)
        => left is not null && right is not null && left.Value < right.Value;

    /// <summary>
    /// Determines whether the value of <paramref name="left"/> is greater than the value of <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if neither is <c>null</c> and the left value is greater than the right value; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(StrongInt64<TStrong>? left, StrongInt64<TStrong>? right)
        => left is not null && right is not null && left.Value > right.Value;

    /// <summary>
    /// Determines whether the value of <paramref name="left"/> is less than or equal to the value of <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if both are <c>null</c>, or neither is and the left value is less than or equal to the right value; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(StrongInt64<TStrong>? left, StrongInt64<TStrong>? right)
        => left is null ? right is null : right is not null && left.Value <= right.Value;

    /// <summary>
    /// Determines whether the value of <paramref name="left"/> is greater than or equal to the value of <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if both are <c>null</c>, or neither is and the left value is greater than or equal to the right value; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(StrongInt64<TStrong>? left, StrongInt64<TStrong>? right)
        => left is null ? right is null : right is not null && left.Value >= right.Value;

    // Typed comparisons with the underlying long value. They bind in preference to the
    // object-based overloads, so comparing with a plain value does not box.

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is equal to the specified <see cref="long"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(StrongInt64<TStrong>? strong, long other)
        => strong is not null && strong.Value == other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is not equal to the specified <see cref="long"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is <c>null</c> or its value is not equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(StrongInt64<TStrong>? strong, long other)
        => strong is null || strong.Value != other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is less than the specified <see cref="long"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is less than <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(StrongInt64<TStrong>? strong, long other)
        => strong is not null && strong.Value < other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is greater than the specified <see cref="long"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is greater than <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(StrongInt64<TStrong>? strong, long other)
        => strong is not null && strong.Value > other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is less than or equal to the specified <see cref="long"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is less than or equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(StrongInt64<TStrong>? strong, long other)
        => strong is not null && strong.Value <= other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is greater than or equal to the specified <see cref="long"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is greater than or equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(StrongInt64<TStrong>? strong, long other)
        => strong is not null && strong.Value >= other;
}
