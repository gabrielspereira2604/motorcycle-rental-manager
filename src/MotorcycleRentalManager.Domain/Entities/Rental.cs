using MotorcycleRentalManager.Domain.Exceptions;

namespace MotorcycleRentalManager.Domain.Entities;

public class Rental
{
    private static readonly Dictionary<int, decimal> PlanDailyRates = new()
    {
        { 7,  30m },
        { 15, 28m },
        { 30, 22m },
        { 45, 20m },
        { 50, 18m }
    };

    private static readonly Dictionary<int, decimal> EarlyReturnPenaltyRates = new()
    {
        { 7,  0.20m },
        { 15, 0.40m }
    };

    private const decimal LateReturnDailyFee = 50m;

    public Guid Id { get; private set; }
    public string Identifier { get; private set; } = string.Empty;
    public Guid DeliveryDriverId { get; private set; }
    public Guid MotorcycleId { get; private set; }
    public int Plan { get; private set; }
    public decimal DailyRate { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public DateOnly ExpectedEndDate { get; private set; }
    public DateOnly? ReturnDate { get; private set; }

    private Rental() { }

    public static Rental Create(
        string identifier,
        Guid deliveryDriverId,
        Guid motorcycleId,
        int plan,
        DateOnly creationDate)
    {
        if (!PlanDailyRates.ContainsKey(plan))
            throw new DomainException($"Invalid plan. Valid plans are: {string.Join(", ", PlanDailyRates.Keys)}.");

        var startDate = creationDate.AddDays(1);
        var expectedEndDate = startDate.AddDays(plan - 1);

        return new Rental
        {
            Id = Guid.NewGuid(),
            Identifier = identifier,
            DeliveryDriverId = deliveryDriverId,
            MotorcycleId = motorcycleId,
            Plan = plan,
            DailyRate = PlanDailyRates[plan],
            StartDate = startDate,
            EndDate = expectedEndDate,
            ExpectedEndDate = expectedEndDate
        };
    }

    public decimal CalculateTotalCost(DateOnly returnDate)
    {
        if (returnDate < StartDate)
            throw new DomainException("Return date cannot be before the rental start date.");

        if (returnDate < ExpectedEndDate)
            return CalculateEarlyReturnCost(returnDate);

        if (returnDate > ExpectedEndDate)
            return CalculateLateReturnCost(returnDate);

        return Plan * DailyRate;
    }

    public void SetReturnDate(DateOnly returnDate)
    {
        if (returnDate < StartDate)
            throw new DomainException("Return date cannot be before the rental start date.");

        ReturnDate = returnDate;
    }

    private decimal CalculateEarlyReturnCost(DateOnly returnDate)
    {
        var daysUsed = returnDate.DayNumber - StartDate.DayNumber + 1;
        var daysNotUsed = ExpectedEndDate.DayNumber - returnDate.DayNumber;
        var usedCost = daysUsed * DailyRate;

        if (!EarlyReturnPenaltyRates.TryGetValue(Plan, out var penaltyRate))
            throw new DomainException($"No early return penalty defined for plan {Plan}.");

        var penalty = daysNotUsed * DailyRate * penaltyRate;
        return usedCost + penalty;
    }

    private decimal CalculateLateReturnCost(DateOnly returnDate)
    {
        var extraDays = returnDate.DayNumber - ExpectedEndDate.DayNumber;
        return Plan * DailyRate + extraDays * LateReturnDailyFee;
    }
}
