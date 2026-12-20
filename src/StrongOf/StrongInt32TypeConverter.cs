// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Globalization;

namespace StrongOf;

/// <summary>
/// A reusable <see cref="TypeConverter"/> for any <see cref="StrongInt32{TStrong}"/> type.
/// Supports conversion from <see cref="int"/> and <see cref="string"/>.
/// </summary>
/// <typeparam name="TStrong">The concrete strong-int32 type.</typeparam>
public class StrongInt32TypeConverter<TStrong> : TypeConverter
    where TStrong : StrongInt32<TStrong>, IStrongOf<int, TStrong>
{
    /// <inheritdoc />
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        => sourceType == typeof(int) || sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    /// <inheritdoc />
    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
        => value switch
        {
            int i => StrongOf<int, TStrong>.From(i),
            string s when int.TryParse(s, NumberStyles.Integer, culture ?? CultureInfo.InvariantCulture, out int parsed)
                => StrongOf<int, TStrong>.From(parsed),
            _ => base.ConvertFrom(context, culture, value)
        };

    /// <inheritdoc />
    /// <remarks>Supports conversion to <see cref="int"/> and to <see cref="string"/> (invariant culture when <c>culture</c> is <c>null</c>).</remarks>
    public override bool CanConvertTo(ITypeDescriptorContext? context, Type? destinationType)
        => destinationType == typeof(int) || destinationType == typeof(string) || base.CanConvertTo(context, destinationType);

    /// <inheritdoc />
    public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType)
    {
        if (value is TStrong strong)
        {
            if (destinationType == typeof(int))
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
