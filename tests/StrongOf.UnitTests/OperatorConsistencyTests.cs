// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.ComponentModel;
using System.Globalization;
using Xunit;

namespace StrongOf.UnitTests;

/// <summary>
/// Covers consistent null handling and accepted operand types across the comparison operators,
/// plus round-tripping through the type converters.
/// </summary>
public sealed class OperatorConsistencyTests
{
    [Fact]
    public void NumericParsingUsesDecimalSeparatorWithoutImplicitGrouping()
    {
        CultureInfo invariant = CultureInfo.InvariantCulture;
        CultureInfo german = CultureInfo.GetCultureInfo("de-DE");
        Assert.False(Amount.TryParse("1,5", invariant, out _));
        Assert.False(Amount.TryParse("12,34".AsSpan(), out _, invariant));
        Assert.False(Amount.TryParse("1,500"u8, invariant, out _));
        Assert.False(Ratio.TryParse("1,5", invariant, out _));
        Assert.False(Ratio.TryParse("1,500".AsSpan(), invariant, out _));
        Assert.False(Ratio.TryParse("1,5"u8, invariant, out _));
        Assert.Throws<FormatException>(() => Amount.Parse("1,5", invariant));
        Assert.Throws<FormatException>(() => Ratio.Parse("1,5"u8, invariant));
        Assert.Equal(1.5m, Amount.Parse("1,5", german).Value);
        Assert.Equal(1.5, Ratio.Parse("1,5", german).Value);
        Assert.Equal(1500d, Ratio.Parse("1.5e3", invariant).Value);
        Assert.True(Amount.TryParse("1,500".AsSpan(), NumberStyles.Number, invariant, out Amount? grouped));
        Assert.Equal(1500m, grouped.Value);
        Assert.Throws<NotSupportedException>(() => new StrongDecimalTypeConverter<Amount>().ConvertFromInvariantString("1,5"));
        Assert.Throws<NotSupportedException>(() => new StrongDoubleTypeConverter<Ratio>().ConvertFromInvariantString("1,5"));
        Assert.Equal(new Amount(1.5m), new StrongDecimalTypeConverter<Amount>().ConvertFrom(null, german, "1,5"));
        Assert.Equal(new Ratio(1.5), new StrongDoubleTypeConverter<Ratio>().ConvertFrom(null, german, "1,5"));
    }

    // Null operands: never throw, compare unequal to any value, two nulls are equal.

    [Fact]
    public void ObjectOrdering_NullLeft_DoesNotThrow()
    {
        Count? count = null;
        Big? big = null;
        Ratio? ratio = null;
        Moment? moment = null;
        Instant? instant = null;

        Assert.False(count < (object)5);
        Assert.False(count > (object)5);
        Assert.False(count <= (object)5);
        Assert.True(count <= (object?)null);
        Assert.False(big >= (object)5L);
        Assert.False(ratio < (object)1.0);
        Assert.False(moment < (object)DateTime.UtcNow);
        Assert.False(instant > (object)DateTimeOffset.UtcNow);
    }

    [Fact]
    public void TimeSpan_NullOrdering_IsConsistent()
    {
        Interval a = new(TimeSpan.FromSeconds(1));
        Interval? none = null;

        // null sorts before any value, like CompareTo.
        Assert.False(a < none);
        Assert.True(a > none);
        Assert.True(none < a);
        Assert.False(a <= none);
        Assert.True(a >= none);
        Assert.True(none <= null);
        Assert.True(none >= null);
        Assert.False(a == none);
        Assert.True(a != none);
    }

    [Fact]
    public void TypedStrongOperators_CompareValues()
    {
        Count one = new(1);
        Count two = new(2);
        Count? none = null;

        Assert.True(one < two);
        Assert.True(two > one);
        Assert.True(one <= new Count(1));
        Assert.True(one == new Count(1));
        Assert.True(one != two);
        Assert.False(one == none);
        Assert.False(one < none);
        Assert.True(none == null);

        Assert.True(new Name("a") == new Name("a"));
        Assert.False(new Name("a") == new Name("A"));
        Assert.True(new Name("a") < new Name("b"));
        Assert.False(new Name("a") < (Name?)null);

        Assert.True(new Flag(false) < new Flag(true));
        Assert.True(new Flag(true) == new Flag(true));

        Assert.True(new Instant(new DateTimeOffset(2024, 1, 1, 12, 0, 0, TimeSpan.Zero))
            == new Instant(new DateTimeOffset(2024, 1, 1, 13, 0, 0, TimeSpan.FromHours(1))));
    }

    // == and the ordering operators accept the same operand types.

    [Fact]
    public void ObjectEquality_AcceptsSameTypesAsOrdering()
    {
        Amount price = new(100m);

        Assert.True(price <= (object)100);
        Assert.True(price >= (object)100);
        Assert.True(price == (object)100);
        Assert.True(price == (object)100L);

        Count count = new(5);
        Assert.True(count == (object)5L);
        Assert.True(count == (object)5.0);
        Assert.True(count == (object)5m);

        Big big = new(5);
        Assert.True(big == (object)5.0);
        Assert.True(big == (object)5m);

        Assert.True(new Ratio(0.5) == (object)0.5m);
    }

    [Fact]
    public void Double_CompareWithDecimal_DoesNotOverflow()
    {
        Ratio nan = new(double.NaN);
        Ratio infinity = new(double.PositiveInfinity);

        Assert.False(nan < (object)1m);
        Assert.False(nan > (object)1m);
        Assert.True(infinity > (object)1m);
    }

    [Fact]
    public void DateTime_CompareWithDateTimeOffset_UsesInstant()
    {
        Moment moment = new(new DateTime(2024, 1, 15, 10, 0, 0, DateTimeKind.Utc));
        DateTimeOffset later = new(2024, 1, 15, 12, 0, 0, TimeSpan.Zero);
        DateTimeOffset same = new(2024, 1, 15, 11, 0, 0, TimeSpan.FromHours(1));

        Assert.True(moment < (object)later);
        Assert.False(moment >= (object)later);
        Assert.True(moment == (object)same);
        Assert.True(moment <= (object)same);

        Instant instant = new(later);
        Assert.True(instant > (object)moment.Value);
    }

    // StrongBoolean supports sorting.

    [Fact]
    public void Boolean_IsComparable()
    {
        List<Flag> flags = [new(true), new(false), new(true)];

        Flag[] sorted = [.. flags.Order()];

        Assert.False(sorted[0].Value);
        Assert.True(sorted[2].Value);
        Assert.Equal(1, new Flag(true).CompareTo((Flag?)null));
        Assert.Throws<ArgumentException>(() => new Flag(true).CompareTo((object)"x"));
    }

    // A factory that rejects the empty value only breaks Empty(), not the whole type.

    [Fact]
    public void Empty_WithRejectingFactory_DoesNotPoisonType()
    {
        Assert.ThrowsAny<Exception>(() => RejectingId.Empty());

        Guid guid = Guid.NewGuid();
        Assert.Equal(guid, RejectingId.Parse(guid.ToString(), CultureInfo.InvariantCulture).Value);
    }

    // Type converters

    [Fact]
    public void TypeConverters_ConvertToPrimitiveAndString()
    {
        TypeConverter countConverter = new StrongInt32TypeConverter<Count>();
        Assert.True(countConverter.CanConvertTo(typeof(int)));
        Assert.Equal(5, countConverter.ConvertTo(new Count(5), typeof(int)));
        Assert.Equal("5", countConverter.ConvertToInvariantString(new Count(5)));

        TypeConverter idConverter = new StrongGuidTypeConverter<Id>();
        Guid guid = Guid.NewGuid();
        Assert.Equal(guid, idConverter.ConvertTo(new Id(guid), typeof(Guid)));

        TypeConverter nameConverter = new StrongStringTypeConverter<Name>();
        Assert.Equal("abc", nameConverter.ConvertToInvariantString(new Name("abc")));
    }

    [Fact]
    public void DateTimeConverter_RoundTripsWithoutLoss()
    {
        TypeConverter converter = new StrongDateTimeTypeConverter<Moment>();
        DateTime value = new DateTime(2024, 1, 15, 10, 0, 0, DateTimeKind.Utc).AddTicks(1234567);

        string? text = converter.ConvertToInvariantString(new Moment(value));
        Moment? roundTripped = (Moment?)converter.ConvertFromInvariantString(text!);

        Assert.Equal("2024-01-15T10:00:00.1234567Z", text);
        Assert.NotNull(roundTripped);
        Assert.Equal(value, roundTripped.Value);
        Assert.Equal(DateTimeKind.Utc, roundTripped.Value.Kind);
    }

    [Fact]
    public void TimeSpanConverter_UsesConstantFormat()
    {
        TypeConverter converter = new StrongTimeSpanTypeConverter<Interval>();

        Assert.Equal("01:02:03", converter.ConvertToInvariantString(new Interval(new TimeSpan(1, 2, 3))));
    }

    [Fact]
    public void Converters_AcceptLosslessWidening()
    {
        Assert.Equal(5L, ((Big)new StrongInt64TypeConverter<Big>().ConvertFrom(5)!).Value);
        Assert.Equal(5.0, ((Ratio)new StrongDoubleTypeConverter<Ratio>().ConvertFrom(5L)!).Value);
        Assert.Equal(5m, ((Amount)new StrongDecimalTypeConverter<Amount>().ConvertFrom(5L)!).Value);
    }

    [Fact]
    public void DecimalConverter_RejectsRoundedEndpointsWithoutOverflow()
    {
        StrongDecimalTypeConverter<Amount> converter = new();
        double limit = (double)decimal.MaxValue;
        Assert.Throws<NotSupportedException>(() => converter.ConvertFrom(limit));
        Assert.Throws<NotSupportedException>(() => converter.ConvertFrom(-limit));
        double inside = double.BitDecrement(limit);
        Assert.Equal((decimal)inside, Assert.IsType<Amount>(converter.ConvertFrom(inside)).Value);
    }

    [Fact]
    public void ConverterOutputMatchesSupportedTypesAndCulture()
    {
        CheckConverter(new StrongInt32TypeConverter<Count>(), new Count(42), 42, "42");
        CheckConverter(new StrongInt64TypeConverter<Big>(), new Big(42), 42L, "42");
        CheckConverter(new StrongDoubleTypeConverter<Ratio>(), new Ratio(1.5), 1.5, "1.5");
        CheckConverter(new StrongDecimalTypeConverter<Amount>(), new Amount(1.5m), 1.5m, "1.5");
        CheckConverter(new StrongGuidTypeConverter<Id>(), new Id(Guid.Empty), Guid.Empty, Guid.Empty.ToString());
        CheckConverter(new StrongBooleanTypeConverter<Flag>(), new Flag(true), true, "True");
        CheckConverter(new StrongDateTimeTypeConverter<Moment>(), new Moment(DateTime.UnixEpoch), DateTime.UnixEpoch, "1970-01-01T00:00:00.0000000Z");
        CheckConverter(new StrongTimeSpanTypeConverter<Interval>(), new Interval(TimeSpan.Zero), TimeSpan.Zero, "00:00:00");
        CheckConverter(new StrongStringTypeConverter<Name>(), new Name("text"), "text", "text");
        CultureInfo german = CultureInfo.GetCultureInfo("de-DE");
        Assert.Equal("1,5", new StrongDoubleTypeConverter<Ratio>().ConvertTo(null, german, new Ratio(1.5), typeof(string)));
        Assert.Equal("1,5", new StrongDecimalTypeConverter<Amount>().ConvertTo(null, german, new Amount(1.5m), typeof(string)));
    }

    private static void CheckConverter<T>(TypeConverter converter, object strong, T value, string text)
    {
        Assert.True(converter.CanConvertTo(typeof(T)));
        Assert.True(converter.CanConvertTo(typeof(string)));
        Assert.False(converter.CanConvertTo(typeof(Uri)));
        Assert.Equal(value, converter.ConvertTo(strong, typeof(T)));
        Assert.Equal(text, converter.ConvertTo(null, null, strong, typeof(string)));
        Assert.Equal(text, converter.ConvertToInvariantString(strong));
        Assert.Throws<NotSupportedException>(() => converter.ConvertTo(strong, typeof(Uri)));
        Assert.Throws<NotSupportedException>(() => converter.ConvertTo(new object(), typeof(Uri)));
    }

    [Fact]
    public void SpanFormattingMatchesUnderlyingValues()
    {
        CheckFormat(new Moment(DateTime.UnixEpoch), "O");
        CheckFormat(new Instant(DateTimeOffset.UnixEpoch), "O");
        CheckFormat(new Interval(TimeSpan.FromTicks(-1)), "c");
        CheckFormat(new Big(long.MinValue), "D");
        CheckFormat(new Ratio(1.5), "F3");

        static void CheckFormat(ISpanFormattable strong, string format)
        {
            Span<char> buffer = stackalloc char[64];
            Assert.True(strong.TryFormat(buffer, out int written, format, CultureInfo.InvariantCulture));
            Assert.Equal(strong.ToString(format, CultureInfo.InvariantCulture), buffer[..written].ToString());
            Assert.False(strong.TryFormat([], out int empty, format, CultureInfo.InvariantCulture));
            Assert.Equal(0, empty);
        }
    }

    [Fact]
    public void DecimalConverter_RejectsNonFiniteDouble()
    {
        StrongDecimalTypeConverter<Amount> converter = new();

        Assert.Throws<NotSupportedException>(() => converter.ConvertFrom(double.NaN));
        Assert.Throws<NotSupportedException>(() => converter.ConvertFrom(double.PositiveInfinity));
    }

    private sealed class Count(int value) : StrongInt32<Count>(value), IStrongOf<int, Count>
    {
        public static Count Create(int value) => new(value);
    }

    private sealed class Big(long value) : StrongInt64<Big>(value), IStrongOf<long, Big>
    {
        public static Big Create(long value) => new(value);
    }

    private sealed class Amount(decimal value) : StrongDecimal<Amount>(value), IStrongOf<decimal, Amount>
    {
        public static Amount Create(decimal value) => new(value);
    }

    private sealed class Ratio(double value) : StrongDouble<Ratio>(value), IStrongOf<double, Ratio>
    {
        public static Ratio Create(double value) => new(value);
    }

    private sealed class Id(Guid value) : StrongGuid<Id>(value), IStrongOf<Guid, Id>
    {
        public static Id Create(Guid value) => new(value);
    }

    private sealed class RejectingId(Guid value) : StrongGuid<RejectingId>(value), IStrongOf<Guid, RejectingId>
    {
        public static RejectingId Create(Guid value)
            => value == Guid.Empty ? throw new ArgumentException("Empty ids are not allowed.", nameof(value)) : new(value);
    }

    private sealed class Moment(DateTime value) : StrongDateTime<Moment>(value), IStrongOf<DateTime, Moment>
    {
        public static Moment Create(DateTime value) => new(value);
    }

    private sealed class Instant(DateTimeOffset value) : StrongDateTimeOffset<Instant>(value), IStrongOf<DateTimeOffset, Instant>
    {
        public static Instant Create(DateTimeOffset value) => new(value);
    }

    private sealed class Interval(TimeSpan value) : StrongTimeSpan<Interval>(value), IStrongOf<TimeSpan, Interval>
    {
        public static Interval Create(TimeSpan value) => new(value);
    }

    private sealed class Flag(bool value) : StrongBoolean<Flag>(value), IStrongOf<bool, Flag>
    {
        public static Flag Create(bool value) => new(value);
    }

    private sealed class Name(string value) : StrongString<Name>(value), IStrongOf<string, Name>
    {
        public static Name Create(string value) => new(value);
    }
}
