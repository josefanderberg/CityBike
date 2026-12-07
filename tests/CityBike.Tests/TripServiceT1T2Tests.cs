using CityBike.Core;
using Moq;

namespace CityBike.Tests;

public class TripServiceT1T2Tests : TripServiceTestBase
{
    [Fact]
    public void EndTrip_UnknownTrip_ReturnsTripNotFoundAndDoesNotCharge()
    {
        Trips.Setup(r => r.GetById(99)).Returns((Trip?)null);

        EndTripResult result = Service.EndTrip(99);

        Assert.Equal(EndTripResult.TripNotFound, result);
        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());
    }

    [Fact]
    public void EndTrip_AlreadyEnded_ReturnsAlreadyEndedAndDoesNotCharge()
    {
        var trip = GivenTrip();
        trip.EndedAtUtc = Start + TimeSpan.FromMinutes(10);
        GivenNow(TimeSpan.FromMinutes(20));

        EndTripResult result = Service.EndTrip(TripId);

        Assert.Equal(EndTripResult.AlreadyEnded, result);
        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());

        Assert.Equal(Start + TimeSpan.FromMinutes(10), trip.EndedAtUtc);
        Trips.Verify(r => r.Save(It.IsAny<Trip>()), Times.Never());
    }
}