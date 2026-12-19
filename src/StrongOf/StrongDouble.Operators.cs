// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Runtime.CompilerServices;

namespace StrongOf;

public abstract partial class StrongDouble<TStrong>
{
    /// <summary>
    /// Determines whether two specified instances of StrongDouble are equal.
    /// </summary>
    /// <param name="strong">The first instance to compare.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>True if strong and value represent the same Double; otherwise, false.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(StrongDouble<TStrong>? strong, object? other)
    {
        if (strong is null)
        {
            return other is null;
        }

        if (other is double doubleValue)
        {
            return strong.Value == doubleValue;
        }

        if (other is StrongDouble<TStrong> otherStrong)
        {
            return strong.Value == otherStrong.Value;
        }

        if (other is float floatValue)
        {
            return strong.Value == floatValue;
        }

        if (other is int intValue)
        {
            return strong.Value == intValue;
        }

        return false;
    }

    /// <summary>
    /// Determines whether two specified instances of StrongDouble are not equal.
    /// </summary>
    /// <param name="strong">The first instance to compare.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>True if strong and other do not represent the same Double; otherwise, false.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(StrongDouble<TStrong>? strong, object? other)
    {
        return (strong == other) is false;
    }

    /// <summary>
    /// Determines whether the value of the current StrongDouble object is less than the value of a specified object.
    /// </summary>
    /// <param name="strong">The current instance.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>True if the value of the current StrongDouble object is less than the value of other; otherwise, false.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(StrongDouble<TStrong> strong, object other)
    {
        if (other is double doubleValue)
        {
            return strong.Value < doubleValue;
        }

        if (other is StrongDouble<TStrong> otherStrong)
        {
            return strong.Value < otherStrong.Value;
        }

        if (other is float floatValue)
        {
            return strong.Value < floatValue;
        }

        if (other is int intValue)
        {
            return strong.Value < intValue;
        }

        if (other is decimal decimalValue)
        {
            return (decimal)strong.Value < decimalValue;
        }

        return false;
    }

    /// <summary>
    /// Determines whether the value of the current StrongDouble object is greater than the value of a specified object.
    /// </summary>
    /// <param name="strong">The current instance.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>True if the value of the current StrongDouble object is greater than the value of other; otherwise, false.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(StrongDouble<TStrong> strong, object other)
    {
        if (other is double doubleValue)
        {
            return strong.Value > doubleValue;
        }

        if (other is StrongDouble<TStrong> otherStrong)
        {
            return strong.Value > otherStrong.Value;
        }

        if (other is float floatValue)
        {
            return strong.Value > floatValue;
        }

        if (other is int intValue)
        {
            return strong.Value > intValue;
        }

        if (other is decimal decimalValue)
        {
            return (decimal)strong.Value > decimalValue;
        }

        return false;
    }

    /// <summary>
    /// Determines whether the value of the current StrongDouble object is less than or equal to the value of a specified object.
    /// </summary>
    /// <param name="strong">The current instance.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>True if the value of the current StrongDouble object is less than or equal to the value of other; otherwise, false.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(StrongDouble<TStrong> strong, object other)
    {
        if (other is double doubleValue)
        {
            return strong.Value <= doubleValue;
        }

        if (other is StrongDouble<TStrong> otherStrong)
        {
            return strong.Value <= otherStrong.Value;
        }

        if (other is float floatValue)
        {
            return strong.Value <= floatValue;
        }

        if (other is int intValue)
        {
            return strong.Value <= intValue;
        }

        if (other is decimal decimalValue)
        {
            return (decimal)strong.Value <= decimalValue;
        }

        return false;
    }

    /// <summary>
    /// Determines whether the value of the current StrongDouble object is greater than or equal to the value of a specified object.
    /// </summary>
    /// <param name="strong">The current instance.</param>
    /// <param name="other">The object to compare.</param>
    /// <returns>True if the value of the current StrongDouble object is greater than or equal to the value of other; otherwise, false.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(StrongDouble<TStrong> strong, object other)
    {
        if (other is double doubleValue)
        {
            return strong.Value >= doubleValue;
        }

        if (other is StrongDouble<TStrong> otherStrong)
        {
            return strong.Value >= otherStrong.Value;
        }

        if (other is float floatValue)
        {
            return strong.Value >= floatValue;
        }

        if (other is int intValue)
        {
            return strong.Value >= intValue;
        }

        if (other is decimal decimalValue)
        {
            return (decimal)strong.Value >= decimalValue;
        }

        return false;
    }

    // Typed comparisons with the underlying double value. They bind in preference to the
    // object-based overloads, so comparing with a plain value does not box.

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is equal to the specified <see cref="double"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator ==(StrongDouble<TStrong>? strong, double other)
        => strong is not null && strong.Value == other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is not equal to the specified <see cref="double"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is <c>null</c> or its value is not equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator !=(StrongDouble<TStrong>? strong, double other)
        => strong is null || strong.Value != other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is less than the specified <see cref="double"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is less than <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <(StrongDouble<TStrong>? strong, double other)
        => strong is not null && strong.Value < other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is greater than the specified <see cref="double"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is greater than <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >(StrongDouble<TStrong>? strong, double other)
        => strong is not null && strong.Value > other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is less than or equal to the specified <see cref="double"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is less than or equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator <=(StrongDouble<TStrong>? strong, double other)
        => strong is not null && strong.Value <= other;

    /// <summary>
    /// Determines whether the value of <paramref name="strong"/> is greater than or equal to the specified <see cref="double"/> value.
    /// </summary>
    /// <param name="strong">The strong instance to compare.</param>
    /// <param name="other">The underlying value to compare with.</param>
    /// <returns><c>true</c> if <paramref name="strong"/> is not <c>null</c> and its value is greater than or equal to <paramref name="other"/>; otherwise, <c>false</c>.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static bool operator >=(StrongDouble<TStrong>? strong, double other)
        => strong is not null && strong.Value >= other;
}
