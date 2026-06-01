using FluentAssertions;
using MotorcycleRentalManager.Domain.Entities;
using MotorcycleRentalManager.Domain.Enums;
using MotorcycleRentalManager.Domain.Exceptions;

namespace MotorcycleRentalManager.UnitTests.Domain;

public class DeliveryDriverTests
{
    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        var driver = DeliveryDriver.Create(
            "driver-01", "João Silva", "12.345.678/0001-99",
            new DateOnly(1990, 5, 20), "CNH-12345", DriverLicenseType.A);

        driver.Identifier.Should().Be("driver-01");
        driver.Name.Should().Be("João Silva");
        driver.DriverLicenseType.Should().Be(DriverLicenseType.A);
        driver.Id.Should().NotBeEmpty();
    }

    [Theory]
    [InlineData(DriverLicenseType.A,  true)]
    [InlineData(DriverLicenseType.AB, true)]
    [InlineData(DriverLicenseType.B,  false)]
    public void IsEligibleToRent_ShouldReflectLicenseType(DriverLicenseType type, bool expected)
    {
        var driver = DeliveryDriver.Create(
            "driver-01", "João Silva", "12.345.678/0001-99",
            new DateOnly(1990, 5, 20), "CNH-12345", type);

        driver.IsEligibleToRent().Should().Be(expected);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Create_WithEmptyName_ShouldThrowDomainException(string name)
    {
        var act = () => DeliveryDriver.Create(
            "driver-01", name, "12.345.678/0001-99",
            new DateOnly(1990, 5, 20), "CNH-12345", DriverLicenseType.A);

        act.Should().Throw<DomainException>().WithMessage("*Name*");
    }

    [Fact]
    public void Create_WithEmptyCnpj_ShouldThrowDomainException()
    {
        var act = () => DeliveryDriver.Create(
            "driver-01", "João Silva", "",
            new DateOnly(1990, 5, 20), "CNH-12345", DriverLicenseType.A);

        act.Should().Throw<DomainException>().WithMessage("*CNPJ*");
    }

    [Fact]
    public void UpdateDriverLicenseImage_WithValidUrl_ShouldUpdateProperty()
    {
        var driver = DeliveryDriver.Create(
            "driver-01", "João Silva", "12.345.678/0001-99",
            new DateOnly(1990, 5, 20), "CNH-12345", DriverLicenseType.A);

        driver.UpdateDriverLicenseImage("driver-licenses/driver-01-cnh.png");

        driver.DriverLicenseImageUrl.Should().Be("driver-licenses/driver-01-cnh.png");
    }

    [Fact]
    public void UpdateDriverLicenseImage_WithEmptyUrl_ShouldThrowDomainException()
    {
        var driver = DeliveryDriver.Create(
            "driver-01", "João Silva", "12.345.678/0001-99",
            new DateOnly(1990, 5, 20), "CNH-12345", DriverLicenseType.A);

        var act = () => driver.UpdateDriverLicenseImage("");

        act.Should().Throw<DomainException>();
    }
}
