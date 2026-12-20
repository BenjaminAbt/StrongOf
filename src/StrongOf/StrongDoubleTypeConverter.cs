// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Globalization;

namespace StrongOf;

/// <summary>
/// A reusable <see cref="TypeConverter"/> for any <see cref="StrongDouble{TStrong}"/> type.
/// Supports conversion from <see cref="double"/>, <see cref="float"/>, <see cref="int"/>,
/// and <see cref="string"/>.
/// </summary>
/// <typeparam name="TStrong">The concrete strong-double type.</typeparam>
public class StrongDoubleTypeConverter<TStrong> : TypeConverter
    where TStrong : StrongDouble<TStrong>, IStrongOf<double, TStrong>
{
    /// <inheritdoc />
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        => sourceType == typeof(double)
           || sourceType == typeof(float)
           || sourceType == typeof(int)
           || sourceType == typeof(long)
           || sourceType == typeof(string)
           || base.CanConvertFrom(context, sourceType);

    /// <inheritdoc />
    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
        => value switch
        {
            double d => StrongOf<double, TStrong>.From(d),
            float f => StrongOf<double, TStrong>.From(f),
            int i => StrongOf<double, TStrong>.From(i),
            long l => StrongOf<double, TStrong>.From(l),
            string s when double.TryParse(s, NumberStyles.Float | NumberStyles.AllowThousands, culture ?? CultureInfo.InvariantCulture, out double parsed)
                => StrongOf<double, TStrong>.From(parsed),
            _ => base.ConvertFrom(context, culture, value)
        };

    /// <inheritdoc />
    /// <remarks>Supports conversion to <see cref="double"/> and to <see cref="string"/> (invariant culture when <c>culture</c> is <c>null</c>).</remarks>
    public override bool CanConvertTo(ITypeDescriptorContext? context, Type? destinationType)
        => destinationType == typeof(double) || destinationType == typeof(string) || base.CanConvertTo(context, destinationType);

    /// <inheritdoc />
    public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType)
    {
        if (value is TStrong strong)
        {
            if (destinationType == typeof(double))
            {
                return strong.Value;
            }

            if (destinationType == typeof(string))
            {
                return strong.Value.ToString(culture ?? CultureInfo.InvariantCulture);
            }
        }

        return base.ConvertTo(context, culture, value, destinationType);
    }
}
