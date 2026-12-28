// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Globalization;

namespace StrongOf;

/// <summary>
/// A reusable <see cref="TypeConverter"/> for any <see cref="StrongDecimal{TStrong}"/> type.
/// Supports conversion from <see cref="decimal"/>, <see cref="double"/>, <see cref="int"/>,
/// and <see cref="string"/>.
/// </summary>
/// <typeparam name="TStrong">The concrete strong-decimal type.</typeparam>
public class StrongDecimalTypeConverter<TStrong> : TypeConverter
    where TStrong : StrongDecimal<TStrong>, IStrongOf<decimal, TStrong>
{
    /// <inheritdoc />
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        => sourceType == typeof(decimal)
           || sourceType == typeof(double)
           || sourceType == typeof(int)
           || sourceType == typeof(long)
           || sourceType == typeof(string)
           || base.CanConvertFrom(context, sourceType);

    /// <inheritdoc />
    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
        => value switch
        {
            decimal d => StrongOf<decimal, TStrong>.From(d),
            double d when IsDecimalRange(d) => StrongOf<decimal, TStrong>.From((decimal)d),
            int i => StrongOf<decimal, TStrong>.From(i),
            long l => StrongOf<decimal, TStrong>.From(l),
            string s when decimal.TryParse(s, StrongDecimal<TStrong>.DefaultStyles, culture ?? CultureInfo.InvariantCulture, out decimal parsed)
                => StrongOf<decimal, TStrong>.From(parsed),
            _ => base.ConvertFrom(context, culture, value)
        };

    /// <inheritdoc />
    /// <remarks>Supports conversion to <see cref="decimal"/> and to <see cref="string"/> (invariant culture when <c>culture</c> is <c>null</c>).</remarks>
    public override bool CanConvertTo(ITypeDescriptorContext? context, Type? destinationType)
        => destinationType == typeof(decimal) || destinationType == typeof(string) || base.CanConvertTo(context, destinationType);

    /// <inheritdoc />
    public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType)
    {
        if (value is TStrong strong)
        {
            if (destinationType == typeof(decimal))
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

    // NaN, infinities and magnitudes beyond decimal's range would throw OverflowException on the cast;
    // they fall through to the base converter's NotSupportedException instead.
    // Both decimal endpoints round outwards to ±2^96 when converted to double.
    private static bool IsDecimalRange(double value)
        => value > (double)decimal.MinValue && value < (double)decimal.MaxValue;
}
