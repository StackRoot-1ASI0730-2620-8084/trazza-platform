using Trazza.Platform.Iam.Domain.Model.ValueObjects;
using GeoLocation = Trazza.Platform.Matchmaking.Domain.Model.ValueObjects.GeoLocation;
using Trazza.Platform.Shared.Domain.Model.ValueObjects;

namespace Trazza.Platform.Tests.Unit;

public class ValueObjectTests
{
    [Theory]
    [InlineData("12345678", true)]
    [InlineData(" 12345678 ", true)]
    [InlineData("1234567", false)]
    [InlineData("1234567A", false)]
    [InlineData(null, false)]
    public void Dni_AcceptsOnlyEightDigits(string? value, bool expected) =>
        Assert.Equal(expected, Dni.Create(value).IsSuccess);

    [Theory]
    [InlineData("20123456789", true)]
    [InlineData("10123456789", true)]
    [InlineData("30123456789", false)]
    [InlineData("2012345678", false)]
    public void Ruc_RequiresPeruvianPrefixAndElevenDigits(string value, bool expected) =>
        Assert.Equal(expected, Ruc.Create(value).IsSuccess);

    [Fact]
    public void EmailAddress_IsNormalizedToLowerCase()
    {
        var email = EmailAddress.Create("  Carrier@Trazza.PE ");

        Assert.True(email.IsSuccess);
        Assert.Equal("carrier@trazza.pe", email.Value!.Value);
    }

    [Fact]
    public void LicensePlate_IsFormattedWithDash()
    {
        var plate = LicensePlate.Create("abc 123");

        Assert.True(plate.IsSuccess);
        Assert.Equal("ABC-123", plate.Value!.Value);
    }

    [Fact]
    public void Money_RoundsAndValidatesCurrency()
    {
        Assert.Equal(10.13m, new Money(10.125m).Amount);
        Assert.True(new Money(5m, "usd").IsValid);
        Assert.False(new Money(5m, "EUR").IsValid);
        Assert.False(new Money(-1m).IsValid);
    }

    [Fact]
    public void GeoLocation_DistanceBetweenLaMolinaAndCercadoIsAbout13Km()
    {
        var laMolina = new GeoLocation(-12.0874, -76.9375);
        var cercado = new GeoLocation(-12.0464, -77.0428);

        var distance = laMolina.DistanceKmTo(cercado);

        Assert.InRange(distance, 11.5, 13.5);
        Assert.Equal(0, laMolina.DistanceKmTo(laMolina), 6);
    }

    [Fact]
    public void GeoLocation_RejectsOutOfRangeCoordinates()
    {
        Assert.True(new GeoLocation(-12.05, -77.04).IsValid);
        Assert.False(new GeoLocation(-91, 0).IsValid);
        Assert.False(new GeoLocation(0, 181).IsValid);
    }
}
