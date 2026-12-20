// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Globalization;
using System.Text;
using Xunit;

namespace StrongOf.UnitTests;

/// <summary>
/// Covers the allocation-free formatting, typed comparison operators and ISO 8601 parsing contracts.
/// </summary>
public sealed class PrimitivePerformanceContractTests
{
    // Typed comparison operators

    [Fact]
    public void Int32_TypedOperators_CompareWithoutObjectOverloads()
    {
        Count count = new(5);
        short five = 5;

        Assert.True(count == 5);
        Assert.True(count == five);
        Assert.False(count != 5);
        Assert.True(count < 6);
        Assert.True(count <= 5);
        Assert.True(count > 4);
        Assert.True(count >= 5);
    }

    [Fact]
    public void Decimal_TypedEquality_WithIntegerLiteral_ComparesValue()
    {
        Amount amount = new(5m);

        // Previously the int was boxed and never equal to the decimal value.
        Assert.True(amount == 5);
        Assert.False(amount != 5);
        Assert.True(amount < 5.5m);
    }

    [Fact]
    public void TypedOperators_WithNullStrong_ReturnFalseExceptInequality()
    {
        Count? missing = null;

        Assert.False(missing == 5);
        Assert.True(missing != 5);
        Assert.False(missing < 5);
        Assert.False(missing >= 5);
    }

    [Fact]
    public void TypedOperators_CoverAllNumericAndTemporalTypes()
    {
        Guid guid = Guid.NewGuid();
        DateTime now = new(2024, 1, 15, 10, 0, 0, DateTimeKind.Utc);
        DateTimeOffset offset = new(now);

        Assert.True(new Big(5L) == 5L);
        Assert.True(new Ratio(0.5) < 1.0);
        Assert.True(new Letter('b') > 'a');
        Assert.True(new Id(guid) == guid);
        Assert.True(new Moment(now) <= now);
        Assert.True(new Instant(offset) == offset);
        Assert.True(new Interval(TimeSpan.FromMinutes(1)) > TimeSpan.Zero);
        Assert.True(new Flag(true) == true);
    }

    // ISpanFormattable / IUtf8SpanFormattable

    [Fact]
    public void Interpolation_UsesUnderlyingFormatting()
    {
        Count count = new(42);
        Amount amount = new(1.5m);
        Guid guid = Guid.Parse("550e8400-e29b-41d4-a716-446655440000");

        Assert.Equal("42", $"{count}");
        Assert.Equal("1.50", string.Create(CultureInfo.InvariantCulture, $"{amount:F2}"));
        Assert.Equal("550e8400e29b41d4a716446655440000", $"{new Id(guid):N}");
        Assert.Equal("x", $"{new Letter('x')}");
    }

    [Fact]
    public void TryFormat_ReturnsFalseWhenDestinationIsTooSmall()
    {
        Span<char> small = stackalloc char[1];

        Assert.False(new Count(1234).TryFormat(small, out int written, default, CultureInfo.InvariantCulture));
        Assert.Equal(0, written);
        Assert.False(new Letter('a').TryFormat(Span<char>.Empty, out written, default, null));
        Assert.Equal(0, written);
    }

    [Fact]
    public void SpanFormattable_IsImplementedByAllFormattableTypes()
    {
        Assert.IsAssignableFrom<ISpanFormattable>(new Count(1));
        Assert.IsAssignableFrom<ISpanFormattable>(new Big(1));
        Assert.IsAssignableFrom<ISpanFormattable>(new Amount(1));
        Assert.IsAssignableFrom<ISpanFormattable>(new Ratio(1));
        Assert.IsAssignableFrom<ISpanFormattable>(new Letter('a'));
        Assert.IsAssignableFrom<ISpanFormattable>(new Id(Guid.Empty));
        Assert.IsAssignableFrom<ISpanFormattable>(new Moment(DateTime.MinValue));
        Assert.IsAssignableFrom<ISpanFormattable>(new Instant(DateTimeOffset.MinValue));
        Assert.IsAssignableFrom<ISpanFormattable>(new Interval(TimeSpan.Zero));
    }

    [Fact]
    public void TimeSpan_TryFormatUtf8_WritesConstantFormat()
    {
        Interval interval = new(new TimeSpan(1, 2, 3, 4));
        Span<byte> buffer = stackalloc byte[32];

        Assert.True(interval.TryFormat(buffer, out int written, "c", CultureInfo.InvariantCulture));
        Assert.Equal("1.02:03:04", Encoding.UTF8.GetString(buffer[..written]));
    }

    // StrongString allocation avoidance

    [Fact]
    public void StringTransforms_ReturnSameInstance_WhenNothingChanges()
    {
        Name name = new("ABC");

        Assert.Same(name, name.Trim());
        Assert.Same(name, name.TrimStart());
        Assert.Same(name, name.TrimEnd());
        Assert.Same(name, name.ToUpperInvariant());
    }

    [Fact]
    public void StringTransforms_ReturnNewInstance_WhenValueChanges()
    {
        Name name = new(" Abc ");

        Assert.Equal("Abc", name.Trim().Value);
        Assert.Equal("abc", name.Trim().ToLowerInvariant().Value);
        Assert.Equal(" Abc ", name.Value);
    }

    [Fact]
    public void SpanParse_Empty_ReturnsCachedEmptyInstance()
    {
        Assert.Same(Name.Empty(), Name.Parse(ReadOnlySpan<char>.Empty, null));
        Assert.True(Name.TryParse(ReadOnlySpan<char>.Empty, null, out Name? parsed));
        Assert.Same(Name.Empty(), parsed);
    }

    // DateTime ISO 8601

    [Theory]
    [InlineData("2023-12-17T14:24:22.6412808+00:00", "2023-12-17T14:24:22.6412808Z", DateTimeKind.Utc)]
    [InlineData("2023-12-17T14:24:22Z", "2023-12-17T14:24:22.0000000Z", DateTimeKind.Utc)]
    [InlineData("2023-12-17T14:24:22+02:00", "2023-12-17T12:24:22.0000000Z", DateTimeKind.Utc)]
    [InlineData("2023-12-17T14:24:22.123Z", "2023-12-17T14:24:22.1230000Z", DateTimeKind.Utc)]
    [InlineData("2023-12-17T14:24Z", "2023-12-17T14:24:00.0000000Z", DateTimeKind.Utc)]
    [InlineData("2023-12-17T14:24:22", "2023-12-17T14:24:22.0000000", DateTimeKind.Unspecified)]
    [InlineData("2023-12-17", "2023-12-17T00:00:00.0000000", DateTimeKind.Unspecified)]
    public void DateTimeIso8601_ParsesConsistently(string input, string expectedRoundTrip, DateTimeKind expectedKind)
    {
        Assert.True(Moment.TryParseIso8601(input, out Moment? parsed));
        Moment created = Moment.FromIso8601(input);

        Assert.Equal(expectedKind, parsed.Value.Kind);
        Assert.Equal(expectedRoundTrip, parsed.ToStringIso8601());
        Assert.Equal(parsed.Value, created.Value);
        Assert.Equal(parsed.Value.Kind, created.Value.Kind);
    }

    [Theory]
    [InlineData("12/31/2024")]
    [InlineData("not a date")]
    [InlineData("2026-02-30T12:34:56Z")]
    [InlineData(" 2023-12-17T14:24:22Z")]
    [InlineData("2023-12-17T14:24:22Z\n")]
    public void DateTimeIso8601_RejectsNonIsoInput(string input)
    {
        Assert.False(Moment.TryParseIso8601(input, out Moment? parsed));
        Assert.Null(parsed);
        Assert.Throws<FormatException>(() => Moment.FromIso8601(input));
    }

    [Fact]
    public void DateTimeIso8601_RoundTripsUtcValues()
    {
        Moment original = new(new DateTime(2024, 2, 29, 23, 59, 59, DateTimeKind.Utc).AddTicks(1234567));

        Moment roundTripped = Moment.FromIso8601(original.ToStringIso8601());

        Assert.Equal(original.Value, roundTripped.Value);
        Assert.Equal(DateTimeKind.Utc, roundTripped.Value.Kind);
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

    private sealed class Letter(char value) : StrongChar<Letter>(value), IStrongOf<char, Letter>
    {
        public static Letter Create(char value) => new(value);
    }

    private sealed class Id(Guid value) : StrongGuid<Id>(value), IStrongOf<Guid, Id>
    {
        public static Id Create(Guid value) => new(value);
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
