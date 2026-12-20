// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Globalization;

namespace StrongOf;

/// <summary>
/// A <see cref="TypeConverter"/> for <see cref="StrongTimeSpan{TStrong}"/> types.
/// Supports conversion from <see cref="TimeSpan"/>, <see cref="string"/>, and <see cref="long"/> (ticks).
/// </summary>
/// <typeparam name="TStrong">The concrete strong TimeSpan type.</typeparam>
public sealed class StrongTimeSpanTypeConverter<TStrong> : TypeConverter
    where TStrong : StrongTimeSpan<TStrong>, IStrongOf<TimeSpan, TStrong>
{
    /// <inheritdoc />
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        => sourceType == typeof(TimeSpan)
        || sourceType == typeof(string)
        || sourceType == typeof(long)
        || base.CanConvertFrom(context, sourceType);

    /// <inheritdoc />
    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
        => value switch
        {
            TimeSpan ts => StrongTimeSpan<TStrong>.From(ts),
            long ticks => StrongTimeSpan<TStrong>.From(TimeSpan.FromTicks(ticks)),
            string s when TimeSpan.TryParse(s, culture ?? CultureInfo.InvariantCulture, out TimeSpan parsed) => StrongTimeSpan<TStrong>.From(parsed),
            _ => base.ConvertFrom(context, culture, value)
        };

    /// <inheritdoc />
    /// <remarks>Supports conversion to <see cref="TimeSpan"/> and to <see cref="string"/> (invariant culture when <c>culture</c> is <c>null</c>).</remarks>
    public override bool CanConvertTo(ITypeDescriptorContext? context, Type? destinationType)
        => destinationType == typeof(TimeSpan) || destinationType == typeof(string) || base.CanConvertTo(context, destinationType);

    /// <inheritdoc />
    public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType)
    {
        if (value is TStrong strong)
        {
            if (destinationType == typeof(TimeSpan))
            {
                return strong.Value;
            }

            if (destinationType == typeof(string))
            {
                return strong.Value.ToString("c", CultureInfo.InvariantCulture);
            }
        }

        return base.ConvertTo(context, culture, value, destinationType);
    }
}
