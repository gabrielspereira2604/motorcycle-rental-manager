using FluentAssertions;
using MotorcycleRentalManager.Domain.Entities;
using MotorcycleRentalManager.Domain.Exceptions;

namespace MotorcycleRentalManager.UnitTests.Domain;

public class RentalTests
{
    private static readonly DateOnly Today = new(2026, 6, 1);
    private static readonly Guid DriverId = Guid.NewGuid();
    private static readonly Guid MotorcycleId = Guid.NewGuid();

    private static Rental CreateRental(int plan) =>
        Rental.Create("rental-01", DriverId, MotorcycleId, plan, Today);

    // ── Creation ────────────────────────────────────────────────

    [Fact]
    public void Create_ShouldSetStartDateToNextDay()
    {
        var rental = CreateRental(7);

        rental.StartDate.Should().Be(Today.AddDays(1));
    }

    [Theory]
    [InlineData(7,  30)]
    [InlineData(15, 28)]
    [InlineData(30, 22)]
    [InlineData(45, 20)]
    [InlineData(50, 18)]
    public void Create_ShouldSetCorrectDailyRate(int plan, decimal expectedRate)
    {
        var rental = CreateRental(plan);

        rental.DailyRate.Should().Be(expectedRate);
    }

    [Theory]
    [InlineData(7)]
    [InlineData(15)]
    [InlineData(30)]
    [InlineData(45)]
    [InlineData(50)]
    public void Create_ShouldSetExpectedEndDateBasedOnPlan(int plan)
    {
        var rental = CreateRental(plan);

        var expectedEnd = Today.AddDays(1).AddDays(plan - 1);
        rental.ExpectedEndDate.Should().Be(expectedEnd);
    }

    [Fact]
    public void Create_WithInvalidPlan_ShouldThrowDomainException()
    {
        var act = () => CreateRental(10);

        act.Should().Throw<DomainException>().WithMessage("*Invalid plan*");
    }

    // ── On-time return ──────────────────────────────────────────

    [Theory]
    [InlineData(7,  210)]  // 7  * 30
    [InlineData(15, 420)]  // 15 * 28
    [InlineData(30, 660)]  // 30 * 22
    [InlineData(45, 900)]  // 45 * 20
    [InlineData(50, 900)]  // 50 * 18
    public void CalculateTotalCost_OnTimeReturn_ShouldChargeFullPlanCost(int plan, decimal expectedCost)
    {
        var rental = CreateRental(plan);

        var cost = rental.CalculateTotalCost(rental.ExpectedEndDate);

        cost.Should().Be(expectedCost);
    }

    // ── Early return ─────────────────────────────────────────────

    [Fact]
    public void CalculateTotalCost_7DayPlan_EarlyReturn_ShouldApply20PercentPenalty()
    {
        // Plan 7 days at R$30/day — return on day 3 (4 days unused)
        // Used:    3 * 30 = 90
        // Penalty: 4 * 30 * 20% = 24
        // Total:   114
        var rental = CreateRental(7);
        var returnDate = rental.StartDate.AddDays(2); // day 3

        var cost = rental.CalculateTotalCost(returnDate);

        cost.Should().Be(114m);
    }

    [Fact]
    public void CalculateTotalCost_15DayPlan_EarlyReturn_ShouldApply40PercentPenalty()
    {
        // Plan 15 days at R$28/day — return on day 10 (5 days unused)
        // Used:    10 * 28 = 280
        // Penalty: 5  * 28 * 40% = 56
        // Total:   336
        var rental = CreateRental(15);
        var returnDate = rental.StartDate.AddDays(9); // day 10

        var cost = rental.CalculateTotalCost(returnDate);

        cost.Should().Be(336m);
    }

    [Fact]
    public void CalculateTotalCost_7DayPlan_ReturnOnLastDay_ShouldChargeExactPlanCost()
    {
        var rental = CreateRental(7);

        var cost = rental.CalculateTotalCost(rental.ExpectedEndDate);

        cost.Should().Be(210m);
    }

    // ── Late return ──────────────────────────────────────────────

    [Fact]
    public void CalculateTotalCost_7DayPlan_LateReturn_ShouldCharge50PerExtraDay()
    {
        // Plan 7 days at R$30/day — return 2 days late
        // Planned: 7 * 30 = 210
        // Extra:   2 * 50 = 100
        // Total:   310
        var rental = CreateRental(7);
        var returnDate = rental.ExpectedEndDate.AddDays(2);

        var cost = rental.CalculateTotalCost(returnDate);

        cost.Should().Be(310m);
    }

    [Fact]
    public void CalculateTotalCost_30DayPlan_LateReturn_ShouldCharge50PerExtraDay()
    {
        // Plan 30 days at R$22/day — return 3 days late
        // Planned: 30 * 22 = 660
        // Extra:   3 * 50 = 150
        // Total:   810
        var rental = CreateRental(30);
        var returnDate = rental.ExpectedEndDate.AddDays(3);

        var cost = rental.CalculateTotalCost(returnDate);

        cost.Should().Be(810m);
    }

    // ── Guard clauses ────────────────────────────────────────────

    [Fact]
    public void CalculateTotalCost_ReturnBeforeStart_ShouldThrowDomainException()
    {
        var rental = CreateRental(7);
        var invalidDate = rental.StartDate.AddDays(-1);

        var act = () => rental.CalculateTotalCost(invalidDate);

        act.Should().Throw<DomainException>().WithMessage("*before*");
    }

    [Fact]
    public void SetReturnDate_WithValidDate_ShouldPersistDate()
    {
        var rental = CreateRental(7);

        rental.SetReturnDate(rental.ExpectedEndDate);

        rental.ReturnDate.Should().Be(rental.ExpectedEndDate);
    }

    [Fact]
    public void SetReturnDate_BeforeStartDate_ShouldThrowDomainException()
    {
        var rental = CreateRental(7);
        var invalidDate = rental.StartDate.AddDays(-1);

        var act = () => rental.SetReturnDate(invalidDate);

        act.Should().Throw<DomainException>();
    }
}
