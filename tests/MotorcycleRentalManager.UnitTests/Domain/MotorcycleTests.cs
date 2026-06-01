using FluentAssertions;
using MotorcycleRentalManager.Domain.Entities;
using MotorcycleRentalManager.Domain.Exceptions;

namespace MotorcycleRentalManager.UnitTests.Domain;

public class MotorcycleTests
{
    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        var motorcycle = Motorcycle.Create("moto-01", 2024, "CG 160", "ABC1234");

        motorcycle.Identifier.Should().Be("moto-01");
        motorcycle.Year.Should().Be(2024);
        motorcycle.Model.Should().Be("CG 160");
        motorcycle.LicensePlate.Should().Be("ABC1234");
        motorcycle.Id.Should().NotBeEmpty();
    }

    [Fact]
    public void Create_ShouldNormalizeLicensePlateToUppercase()
    {
        var motorcycle = Motorcycle.Create("moto-01", 2023, "Fan 125", "abc1234");

        motorcycle.LicensePlate.Should().Be("ABC1234");
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Create_WithEmptyIdentifier_ShouldThrowDomainException(string identifier)
    {
        var act = () => Motorcycle.Create(identifier, 2024, "CG 160", "ABC1234");

        act.Should().Throw<DomainException>().WithMessage("*Identifier*");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_WithInvalidYear_ShouldThrowDomainException(int year)
    {
        var act = () => Motorcycle.Create("moto-01", year, "CG 160", "ABC1234");

        act.Should().Throw<DomainException>().WithMessage("*Year*");
    }

    [Fact]
    public void Create_WithEmptyModel_ShouldThrowDomainException()
    {
        var act = () => Motorcycle.Create("moto-01", 2024, "", "ABC1234");

        act.Should().Throw<DomainException>().WithMessage("*Model*");
    }

    [Fact]
    public void Create_WithEmptyLicensePlate_ShouldThrowDomainException()
    {
        var act = () => Motorcycle.Create("moto-01", 2024, "CG 160", "");

        act.Should().Throw<DomainException>().WithMessage("*plate*");
    }

    [Fact]
    public void UpdateLicensePlate_ShouldNormalizeToUppercase()
    {
        var motorcycle = Motorcycle.Create("moto-01", 2024, "CG 160", "ABC1234");

        motorcycle.UpdateLicensePlate("xyz9999");

        motorcycle.LicensePlate.Should().Be("XYZ9999");
    }

    [Fact]
    public void UpdateLicensePlate_WithEmptyValue_ShouldThrowDomainException()
    {
        var motorcycle = Motorcycle.Create("moto-01", 2024, "CG 160", "ABC1234");

        var act = () => motorcycle.UpdateLicensePlate("");

        act.Should().Throw<DomainException>();
    }
}
