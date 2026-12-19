// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Runtime.CompilerServices;

namespace StrongOf;

public abstract partial class StrongGuid<TStrong>
{
    /// <summary>
    /// Determines whether two specified instances are equal.
    /// </summary>
    /// <param name="strong">The first instance to compare.</param>
    /// <param name="other">The object to compare. Can be a <see cref="Guid"/> or another <see cref="StrongGuid{TStrong}"/>.</param>
    /// <returns><c>true</c> if both represent the same <see cref="Guid"/>; otherwise, <c>false</c>.</returns>
    /// <example>
    /// <code>
    /// UserId id1 = new(Guid.Parse("550e8400-e29b-41d4-a716-446655440000"));
    /// UserId id2 = new(Guid.Parse("550e8400-e29b-41d4-a716-446655440000"));
    /// Guid rawGuid = Guid.Parse("550e8400-e29b-41d4-a716-446655440000");
    ///
    /// bool equal = id1 == id2;      // true
    /// bool equalRaw = id1 == rawGuid; // true
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(StrongGuid<TStrong>? strong, object? other)
    {
        if (strong is null)
        {
            return other is null;
        }

        if (other is Guid guidValue)
        {
            return strong.Value == guidValue;
        }

        if (other is StrongGuid<TStrong> otherStrong)
        {
            return strong.Value == otherStrong.Value;
        }

        return false;
    }

    /// <summary>
    /// Determines whether two specified instances are not equal.
    /// </summary>
    /// <param name="strong">The first instance to compare.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns><c>true</c> if they do not represent the same <see cref="Guid"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(StrongGuid<TStrong>? strong, object? other)
    {
        return (strong == other) is false;
    }

    /// <summary>
    /// Determines whether the left operand is greater than the right operand.
    /// </summary>
    /// <param name="strong">The left-hand operand.</param>
    /// <param name="other">The right-hand operand. Can be a <see cref="Guid"/> or <see cref="StrongGuid{TStrong}"/>.</param>
    /// <returns><c>true</c> if left is greater than right; otherwise, <c>false</c>.</returns>
    /// <example>
    /// <code>
    /// UserId id1 = new(Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"));
    /// UserId id2 = new(Guid.Parse("00000000-0000-0000-0000-000000000000"));
    ///
    /// bool result = id1 > id2; // true
    /// </code>
    /// </example>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(StrongGuid<TStrong>? strong, object? other)
    {
        if (strong is null)
        {
            return false;
        }

        if (other is Guid guidValue)
        {
            return strong.Value > guidValue;
        }

        if (other is StrongGuid<TStrong> otherStrong)
        {
            return strong.Value > otherStrong.Value;
        }

        return false;
    }

    /// <summary>
    /// Determines whether the left operand is less than the right operand.
    /// </summary>
    /// <param name="strong">The left-hand operand.</param>
    /// <param name="other">The right-hand operand.</param>
    /// <returns><c>true</c> if left is less than right; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(StrongGuid<TStrong>? strong, object? other)
    {
        if (strong is null)
        {
            return false;
        }

        if (other is Guid guidValue)
        {
            return strong.Value < guidValue;
        }

        if (other is StrongGuid<TStrong> otherStrong)
        {
            return strong.Value < otherStrong.Value;
        }

        return false;
    }

    /// <summary>
    /// Determines whether the left operand is greater than or equal to the right operand.
    /// </summary>
    /// <param name="strong">The left-hand operand.</param>
    /// <param name="other">The right-hand operand.</param>
    /// <returns><c>true</c> if left is greater than or equal to right; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(StrongGuid<TStrong>? strong, object? other)
    {
        if (strong is null)
        {
            return other is null;
        }

        if (other is Guid guidValue)
        {
            return strong.Value >= guidValue;
        }

        if (other is StrongGuid<TStrong> otherStrong)
        {
            return strong.Value >= otherStrong.Value;
        }

        return false;
    }

    /// <summary>
    /// Determines whether the left operand is less than or equal to the right operand.
    /// </summary>
    /// <param name="strong">The left-hand operand.</param>
    /// <param name="other">The right-hand operand.</param>
    /// <returns><c>true</c> if left is less than or equal to right; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(StrongGuid<TStrong>? strong, object? other)
    {
        if (strong is null)
        {
            return other is null;
        }

        if (other is Guid guidValue)
        {
            return strong.Value <= guidValue;
        }

        if (other is StrongGuid<TStrong> otherStrong)
        {
            return strong.Value <= otherStrong.Value;
        }

        return false;
    }

    // Typed comparisons between two instances of the same strong type. Without them, comparing two
    // strong values binds to the object-based overloads and runs a chain of type checks.
    // A null operand compares unequal to any value; two null operands are equal.

    /// <summary>
    /// Determines whether two <see cref="StrongGuid{TStrong}"/> instances represent the same value.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if both are <c>null</c> or both represent the same value; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(StrongGuid<TStrong>? left, StrongGuid<TStrong>? right)
        => left is null ? right is null : right is not null && left.Value == right.Value;

    /// <summary>
    /// Determines whether two <see cref="StrongGuid{TStrong}"/> instances do not represent the same value.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if exactly one is <c>null</c> or they represent different values; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(StrongGuid<TStrong>? left, StrongGuid<TStrong>? right)
        => !(left == right);

    /// <summary>
    /// Determines whether the value of <paramref name="left"/> is less than the value of <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if neither is <c>null</c> and the left value is less than the right value; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(StrongGuid<TStrong>? left, StrongGuid<TStrong>? right)
        => left is not null && right is not null && left.Value < right.Value;

    /// <summary>
    /// Determines whether the value of <paramref name="left"/> is greater than the value of <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if neither is <c>null</c> and the left value is greater than the right value; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(StrongGuid<TStrong>? left, StrongGuid<TStrong>? right)
        => left is not null && right is not null && left.Value > right.Value;

    /// <summary>
    /// Determines whether the value of <paramref name="left"/> is less than or equal to the value of <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if both are <c>null</c>, or neither is and the left value is less than or equal to the right value; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(StrongGuid<TStrong>? left, StrongGuid<TStrong>? right)
        => left is null ? right is null : right is not null && left.Value <= right.Value;

    /// <summary>
    /// Determines whether the value of <paramref name="left"/> is greater than or equal to the value of <paramref name="right"/>.
    /// </summary>
    /// <param name="left">The first instance to compare.</param>
    /// <param name="right">The second instance to compare.</param>
    /// <returns><c>true</c> if both are <c>null</c>, or neither is and the left value is greater than or equal to the right value; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(StrongGuid<TStrong>? left, StrongGuid<TStrong>? right)
        => left is null ? right is null : right is not null && left.Value >= right.Value;

    // Typed comparisons with the underlying Guid value. They bind in preference to the
    // object-based overloads, so comparing with a plain value does not box.

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is equal to the specified <see cref="Guid"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(StrongGuid<TStrong>? strong, Guid other)
        => strong is not null && strong.Value == other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is not equal to the specified <see cref="Guid"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is <c>null</c> or its value is not equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(StrongGuid<TStrong>? strong, Guid other)
        => strong is null || strong.Value != other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is less than the specified <see cref="Guid"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is less than <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(StrongGuid<TStrong>? strong, Guid other)
        => strong is not null && strong.Value < other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is greater than the specified <see cref="Guid"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is greater than <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(StrongGuid<TStrong>? strong, Guid other)
        => strong is not null && strong.Value > other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is less than or equal to the specified <see cref="Guid"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is less than or equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(StrongGuid<TStrong>? strong, Guid other)
        => strong is not null && strong.Value <= other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is greater than or equal to the specified <see cref="Guid"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is greater than or equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(StrongGuid<TStrong>? strong, Guid other)
        => strong is not null && strong.Value >= other;
}
