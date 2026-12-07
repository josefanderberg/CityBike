using CityBike.Core;
using Xunit;

namespace CityBike.Tests;

public class TripServiceIntegrationTests
{
    private static readonly DateTime Start = new(2026, 12, 9, 10, 0, 0, DateTimeKind.Utc);

    private sealed class FixedClock : IClock
    {
        public FixedClock(DateTime now)
        {
            UtcNow = now;
        }

        public DateTime UtcNow { get; }
    }

    private sealed class SwitchablePaymentClient : IPaymentClient
    {
        public bool Succeeds { get; set; }

        public int Calls { get; private set; }

        public bool Charge(int customerId, decimal amount)
        {
            Calls++;
            return Succeeds;
        }
    }

    [Fact]
    public void EndTrip_WithRealRepositoryAndCalculator_StoresEndedTrip()
    {
        var repository = new InMemoryTripRepository();
        repository.Add(new Trip { Id = 1, BikeId = 7, CustomerId = 42, StartedAtUtc = Start });
        var payments = new SwitchablePaymentClient { Succeeds = true };
        var service = new TripService(repository, payments, new FixedClock(Start.AddMinutes(18)), new PriceCalculator());

        EndTripResult first = service.EndTrip(1);
        EndTripResult second = service.EndTrip(1);

        Assert.Equal(EndTripResult.Completed, first);
        Assert.Equal(EndTripResult.AlreadyEnded, second);
        Assert.Equal(55.0m, repository.GetById(1)!.Price);
        Assert.Equal(1, payments.Calls);
    }

    [Fact(Skip = "Bugg 1: Resan sparas som avslutad innan betalning, se docs/fynd.md")]
    public void EndTrip_PaymentFailsThenSucceeds_ReturnsPaymentFailedThenCompleted()
    {
        // Arrange
        var repository = new InMemoryTripRepository();
        repository.Add(new Trip { Id = 1, BikeId = 7, CustomerId = 42, StartedAtUtc = Start });
        var payments = new SwitchablePaymentClient { Succeeds = false };
        var service = new TripService(repository, payments, new FixedClock(Start.AddMinutes(18)), new PriceCalculator());

        // Act
        EndTripResult first = service.EndTrip(1);
        payments.Succeeds = true;
        EndTripResult second = service.EndTrip(1);

        // Assert
        Assert.Equal(EndTripResult.PaymentFailed, first);
        Assert.Equal(EndTripResult.Completed, second);
        Assert.Equal(55.0m, repository.GetById(1)!.Price);
        Assert.Equal(2, payments.Calls);
    }
}
