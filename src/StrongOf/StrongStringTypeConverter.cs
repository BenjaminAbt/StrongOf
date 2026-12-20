// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Globalization;

namespace StrongOf;

/// <summary>
/// A reusable <see cref="TypeConverter"/> for any <see cref="StrongString{TStrong}"/> type.
/// Eliminates per-type boilerplate: add <c>[TypeConverter(typeof(StrongStringTypeConverter&lt;MyType&gt;))]</c>
/// to your domain class instead of writing a dedicated converter class.
/// </summary>
/// <typeparam name="TStrong">The concrete strong-string type.</typeparam>
public class StrongStringTypeConverter<TStrong> : TypeConverter
    where TStrong : StrongString<TStrong>, IStrongOf<string, TStrong>
{
    /// <inheritdoc />
    public override bool CanConvertFrom(ITypeDescriptorContext? context, Type sourceType)
        => sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);

    /// <inheritdoc />
    public override object? ConvertFrom(ITypeDescriptorContext? context, CultureInfo? culture, object value)
        => value is string s ? StrongOf<string, TStrong>.From(s) : base.ConvertFrom(context, culture, value);

    /// <inheritdoc />
    public override bool CanConvertTo(ITypeDescriptorContext? context, Type? destinationType)
        => destinationType == typeof(string) || base.CanConvertTo(context, destinationType);

    /// <inheritdoc />
    public override object? ConvertTo(ITypeDescriptorContext? context, CultureInfo? culture, object? value, Type destinationType)
        => value is TStrong strong && destinationType == typeof(string)
            ? strong.Value
            : base.ConvertTo(context, culture, value, destinationType);
}
