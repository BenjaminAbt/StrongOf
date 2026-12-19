// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Runtime.CompilerServices;

namespace StrongOf;

public abstract partial class StrongDateTimeOffset<TStrong>
{
    /// <summary>
    /// Determines whether two specified instances of <see cref="StrongDateTimeOffset{TStrong}"/> are equal.
    /// </summary>
    /// <param name="strong">The first instance to compare.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>
    /// <c>true</c> if <paramref name="strong"/> and <paramref name="other"/> represent the same value;
    /// otherwise, <c>false</c>.
    /// </returns>
    /// <example>
    /// <code>
    /// CreatedAt createdAt1 = new(DateTimeOffset.UtcNow);
    /// CreatedAt createdAt2 = new(DateTimeOffset.UtcNow);
    /// bool areEqual = createdAt1 == createdAt2;
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(StrongDateTimeOffset<TStrong>? strong, object? other)
    {
        if (strong is null)
        {
            return other is null;
        }

        if (other is DateTimeOffset dtValue)
        {
            return strong.Value == dtValue;
        }

        if (other is StrongDateTimeOffset<TStrong> otherStrong)
        {
            return strong.Value == otherStrong.Value;
        }

        if (other is DateTime dateTimeValue)
        {
            return strong.Value.UtcDateTime == dateTimeValue.ToUniversalTime();
        }

        return false;
    }

    /// <summary>
    /// Determines whether two specified instances of <see cref="StrongDateTimeOffset{TStrong}"/> are not equal.
    /// </summary>
    /// <param name="strong">The first instance to compare.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>
    /// <c>true</c> if <paramref name="strong"/> and <paramref name="other"/> do not represent the same value;
    /// otherwise, <c>false</c>.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(StrongDateTimeOffset<TStrong>? strong, object? other)
    {
        return (strong == other) is false;
    }

    /// <summary>
    /// Determines whether a <see cref="StrongDateTimeOffset{TStrong}"/> is less than another object.
    /// </summary>
    /// <param name="strong">The strong type instance to compare.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>
    /// <c>true</c> if <paramref name="strong"/> is less than <paramref name="other"/>;
    /// otherwise, <c>false</c>.
    /// </returns>
    /// <example>
    /// <code>
    /// CreatedAt createdAt = new(DateTimeOffset.UtcNow.AddDays(-1));
    /// bool isEarlier = createdAt &lt; DateTimeOffset.UtcNow; // true
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(StrongDateTimeOffset<TStrong>? strong, object? other)
    {
        if (strong is null)
        {
            return false;
        }

        if (other is DateTimeOffset dtoValue)
        {
            return strong.Value < dtoValue;
        }

        if (other is StrongDateTimeOffset<TStrong> otherStrong)
        {
            return strong.Value < otherStrong.Value;
        }

        if (other is DateTime dtValue)
        {
            return strong.Value.UtcDateTime < dtValue.ToUniversalTime();
        }

        return false;
    }

    /// <summary>
    /// Determines whether a <see cref="StrongDateTimeOffset{TStrong}"/> is greater than another object.
    /// </summary>
    /// <param name="strong">The strong type instance to compare.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>
    /// <c>true</c> if <paramref name="strong"/> is greater than <paramref name="other"/>;
    /// otherwise, <c>false</c>.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(StrongDateTimeOffset<TStrong>? strong, object? other)
    {
        if (strong is null)
        {
            return false;
        }

        if (other is DateTimeOffset dtoValue)
        {
            return strong.Value > dtoValue;
        }

        if (other is StrongDateTimeOffset<TStrong> otherStrong)
        {
            return strong.Value > otherStrong.Value;
        }

        if (other is DateTime dtValue)
        {
            return strong.Value.UtcDateTime > dtValue.ToUniversalTime();
        }

        return false;
    }

    /// <summary>
    /// Determines whether a <see cref="StrongDateTimeOffset{TStrong}"/> is less than or equal to another object.
    /// </summary>
    /// <param name="strong">The strong type instance to compare.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>
    /// <c>true</c> if <paramref name="strong"/> is less than or equal to <paramref name="other"/>;
    /// otherwise, <c>false</c>.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(StrongDateTimeOffset<TStrong>? strong, object? other)
    {
        if (strong is null)
        {
            return other is null;
        }

        if (other is DateTimeOffset dtoValue)
        {
            return strong.Value <= dtoValue;
        }

        if (other is StrongDateTimeOffset<TStrong> otherStrong)
        {
            return strong.Value <= otherStrong.Value;
        }

        if (other is DateTime dtValue)
        {
            return strong.Value.UtcDateTime <= dtValue.ToUniversalTime();
        }

        return false;
    }

    /// <summary>
    /// Determines whether a <see cref="StrongDateTimeOffset{TStrong}"/> is greater than or equal to another object.
    /// </summary>
    /// <param name="strong">The strong type instance to compare.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>
    /// <c>true</c> if <paramref name="strong"/> is greater than or equal to <paramref name="other"/>;
    /// otherwise, <c>false</c>.
    /// </returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(StrongDateTimeOffset<TStrong>? strong, object? other)
    {
        if (strong is null)
        {
            return other is null;
        }

        if (other is DateTimeOffset dtoValue)
        {
            return strong.Value >= dtoValue;
        }

        if (other is StrongDateTimeOffset<TStrong> otherStrong)
        {
            return strong.Value >= otherStrong.Value;
        }

        if (other is DateTime dtValue)
        {
            return strong.Value.UtcDateTime >= dtValue.ToUniversalTime();
        }

        return false;
    }

    // Typed comparisons between two instances of the same strong type. Without them, comparing two
    // strong values binds to the object-based overloads and runs a chain of type checks.
    // A null operand compares unequal to any value; two null operands are equal.

    /// <summary>
    /// Determines whether two <see cref="StrongDateTimeOffset{TStrong}"/> instances represent the same value.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if both are <c>null</c> or both represent the same value; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(StrongDateTimeOffset<TStrong>? left, StrongDateTimeOffset<TStrong>? right)
        => left is null ? right is null : right is not null && left.Value == right.Value;

    /// <summary>
    /// Determines whether two <see cref="StrongDateTimeOffset{TStrong}"/> instances do not represent the same value.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if exactly one is <c>null</c> or they represent different values; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(StrongDateTimeOffset<TStrong>? left, StrongDateTimeOffset<TStrong>? right)
        => !(left == right);

    /// <summary>
    /// Determines whether the value of <paramref name="left"/> is less than the value of <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if neither is <c>null</c> and the left value is less than the right value; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(StrongDateTimeOffset<TStrong>? left, StrongDateTimeOffset<TStrong>? right)
        => left is not null && right is not null && left.Value < right.Value;

    /// <summary>
    /// Determines whether the value of <paramref name="left"/> is greater than the value of <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if neither is <c>null</c> and the left value is greater than the right value; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(StrongDateTimeOffset<TStrong>? left, StrongDateTimeOffset<TStrong>? right)
        => left is not null && right is not null && left.Value > right.Value;

    /// <summary>
    /// Determines whether the value of <paramref name="left"/> is less than or equal to the value of <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if both are <c>null</c>, or neither is and the left value is less than or equal to the right value; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(StrongDateTimeOffset<TStrong>? left, StrongDateTimeOffset<TStrong>? right)
        => left is null ? right is null : right is not null && left.Value <= right.Value;

    /// <summary>
    /// Determines whether the value of <paramref name="left"/> is greater than or equal to the value of <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if both are <c>null</c>, or neither is and the left value is greater than or equal to the right value; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(StrongDateTimeOffset<TStrong>? left, StrongDateTimeOffset<TStrong>? right)
        => left is null ? right is null : right is not null && left.Value >= right.Value;

    // Typed comparisons with the underlying DateTimeOffset value. They bind in preference to the
    // object-based overloads, so comparing with a plain value does not box.

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is equal to the specified <see cref="DateTimeOffset"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(StrongDateTimeOffset<TStrong>? strong, DateTimeOffset other)
        => strong is not null && strong.Value == other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is not equal to the specified <see cref="DateTimeOffset"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is <c>null</c> or its value is not equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(StrongDateTimeOffset<TStrong>? strong, DateTimeOffset other)
        => strong is null || strong.Value != other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is less than the specified <see cref="DateTimeOffset"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is less than <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(StrongDateTimeOffset<TStrong>? strong, DateTimeOffset other)
        => strong is not null && strong.Value < other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is greater than the specified <see cref="DateTimeOffset"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is greater than <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(StrongDateTimeOffset<TStrong>? strong, DateTimeOffset other)
        => strong is not null && strong.Value > other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is less than or equal to the specified <see cref="DateTimeOffset"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is less than or equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(StrongDateTimeOffset<TStrong>? strong, DateTimeOffset other)
        => strong is not null && strong.Value <= other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is greater than or equal to the specified <see cref="DateTimeOffset"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is greater than or equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(StrongDateTimeOffset<TStrong>? strong, DateTimeOffset other)
        => strong is not null && strong.Value >= other;
}
