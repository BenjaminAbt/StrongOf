// Copyright © BEN ABT (https://benjamin-abt.com) - all rights reserved

using System.Globalization;

namespace StrongOf.Domains.UnitTests;

/// <summary>
/// Regression tests for validation, equality and formatting defects in the domain types.
/// </summary>
public sealed class DomainRegressionTests
{
    // Case-insensitive equality must be consistent across Equals, IEquatable<T>, == and hashing.

    [Fact]
    public void CaseInsensitiveTypes_DeduplicateInHashSet()
    {
        Assert.Single(new HashSet<HostName> { new("Example.com"), new("example.COM") });
        Assert.Single(new HashSet<CurrencyCode> { new("EUR"), new("eur") });
        Assert.Single(new HashSet<CountryCode> { new("DE"), new("de") });
        Assert.Single(new HashSet<LanguageCode> { new("en"), new("EN") });
        Assert.Single(new HashSet<Locale> { new("en-US"), new("EN-us") });
        Assert.Single(new HashSet<FileExtension> { new(".PDF"), new(".pdf") });
        Assert.Single(new HashSet<MimeType> { new("Text/Plain"), new("text/plain") });
        Assert.Single(new HashSet<MacAddress> { new("AA:BB:CC:DD:EE:FF"), new("aa:bb:cc:dd:ee:ff") });
    }

    [Fact]
    public void CaseInsensitiveTypes_EqualityOperatorsMatchEquals()
    {
        HostName upper = new("A.com");
        HostName lower = new("a.com");
        HostName? missing = null;

        Assert.True(upper == lower);
        Assert.False(upper != lower);
        Assert.True(EqualityComparer<HostName>.Default.Equals(upper, lower));
        Assert.False(upper == missing);
        Assert.True(missing == null);
    }

    // Regex anchors must not accept a trailing newline.

    [Theory]
    [InlineData("a@b.com\n")]
    [InlineData("a@b.com\r\n")]
    public void EmailAddress_RejectsTrailingNewline(string value)
        => Assert.False(EmailAddress.TryCreate(value, out _));

    [Fact]
    public void AnchoredPatterns_RejectTrailingNewline()
    {
        Assert.False(new Username("bob\n").IsValidFormat());
        Assert.False(new Slug("abc\n").IsValidFormat());
        Assert.False(new Sku("ABC-1\n").IsValidFormat());
        Assert.False(new ColorHex("#FFFFFF\n").IsValidFormat());
        Assert.False(new HouseNumber("12\n").IsValidFormat());
        Assert.False(new PhoneNumber("+49 30 1234567\n").IsValidFormat());
    }

    [Fact]
    public void HostName_RejectsHyphenAtLabelBoundaries()
    {
        Assert.False(new HostName("example.-com").IsValidFormat());
        Assert.False(new HostName("example.com-").IsValidFormat());
        Assert.True(new HostName("my-host.example.com").IsValidFormat());
    }

    [Theory]
    [InlineData("123456789|", false)]
    [InlineData("1|2|3|4|5|6|7|8|9|X", false)]
    [InlineData("٠٣٠٦٤٠٦١٥٢", false)]
    [InlineData("0-8044-2957-X", true)]
    [InlineData("0-8044-2957-x", true)]
    [InlineData("978-0-306-40615-7", true)]
    public void Isbn_ValidatesSeparatorsAndDigits(string value, bool expected)
        => Assert.Equal(expected, new Isbn(value).IsValidFormat());

    [Fact]
    public void Isbn_ToNormalizedString_RemovesSeparators()
    {
        Assert.Equal("9780306406157", new Isbn("978-0 306-40615-7").ToNormalizedString());
        Assert.Equal("9780306406157", new Isbn("9780306406157").ToNormalizedString());
    }

    [Fact]
    public void MacAddress_RequiresConsistentSeparators()
    {
        Assert.False(new MacAddress("00:11-22:33-44:55").IsValidFormat());
        Assert.True(new MacAddress("00:11:22:33:44:55").IsValidFormat());
        Assert.True(new MacAddress("00-11-22-33-44-55").IsValidFormat());
        Assert.True(new MacAddress("001122334455").IsValidFormat());
    }

    // IBAN

    [Fact]
    public void Iban_MembersIgnoreSpacesAndCase()
    {
        Iban iban = new(" de89 3704 0044 0532 0130 00");

        Assert.True(iban.IsValidFormat());
        Assert.Equal("DE", iban.GetCountryCode());
        Assert.Equal("DE89 3704 0044 0532 0130 00", iban.ToFormattedString());
    }

    [Theory]
    [InlineData("DE89 3704 0044 0532 0130 00", true)]
    [InlineData("GB29NWBK60161331926819", true)]
    [InlineData("gb29nwbk60161331926819", true)]
    [InlineData("DE88 3704 0044 0532 0130 00", false)]
    [InlineData("NOTANIBAN", false)]
    [InlineData("", false)]
    public void Iban_IsValidChecksum(string value, bool expected)
        => Assert.Equal(expected, new Iban(value).IsValidChecksum());

    [Fact]
    public void Iban_TooLong_IsInvalidAndFormatsUnchanged()
    {
        string value = new('1', 40);
        Iban iban = new(value);

        Assert.False(iban.IsValidFormat());
        Assert.Equal(value, iban.ToFormattedString());
    }

    // Numeric parsing must not throw for values that pass validation.

    [Theory]
    [InlineData("12A", 12)]
    [InlineData("12/3", 12)]
    [InlineData("99999999999", 0)]
    [InlineData("A1", 0)]
    public void HouseNumber_GetNumericPart_DoesNotThrow(string value, int expected)
        => Assert.Equal(expected, new HouseNumber(value).GetNumericPart());

    [Fact]
    public void HouseNumber_RejectsNonAsciiDigits()
        => Assert.False(new HouseNumber("١٢").IsValidFormat());

    // ASCII-only codes

    [Fact]
    public void Codes_RejectNonAsciiLetters()
    {
        Assert.False(new CountryCode("ÄÖ").IsValidFormat());
        Assert.False(new CurrencyCode("ÄÖÜ").IsValidFormat());
        Assert.False(new ZipCode("١٢٣٤٥").IsValidUsFormat());
        Assert.True(new ZipCode("12345-6789").IsValidUsFormat());
    }

    // Culture and caching

    [Fact]
    public void GeoCoordinate_ToString_IsCultureInvariant()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("de-DE");
            Assert.Equal("52.52,13.405", GeoCoordinate.From(52.52m, 13.405m).ToString());
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Fact]
    public void GeoCoordinate_DistanceTo_NullThrows()
        => Assert.Throws<ArgumentNullException>(() => GeoCoordinate.From(0m, 0m).DistanceTo(null!));

    [Fact]
    public void GeoCoordinate_DistanceTo_AntipodalPointsIsFinite()
    {
        double distance = GeoCoordinate.From(0m, 0m).DistanceTo(GeoCoordinate.From(0m, 180m));

        Assert.True(double.IsFinite(distance));
    }

    [Fact]
    public void WellKnownInstances_AreCached()
    {
        Assert.Same(Port.Http, Port.Http);
        Assert.Same(Quantity.Zero, Quantity.Zero);
        Assert.Same(EntityId.Empty, EntityId.Empty);
    }

    [Fact]
    public void TimeZoneId_UnknownId_ReturnsFalse()
    {
        Assert.False(new TimeZoneId("Not/AZone").TryGetTimeZone(out TimeZoneInfo? timeZone));
        Assert.Null(timeZone);
        Assert.True(new TimeZoneId("UTC").TryGetTimeZone(out timeZone));
        Assert.NotNull(timeZone);
    }
}
