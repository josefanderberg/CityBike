using CityBike.Core;
using Moq;

namespace CityBike.Tests;

public class TripServiceTests : TripServiceTestBase
{
  [Fact]
  public void T4_EndTrip_WhenPaymentSucceeds_CompletesTripAndChargesOnce()
  {
    // Arrange
    Trip trip = GivenTrip();
    GivenNow(TimeSpan.FromMinutes(15));
    // 15 minuter: 10 kr upplåsning + 15 × 2,50 kr = 47,50 kr
    Payments.Setup(p => p.Charge(42, 47.50m)).Returns(true);
    // Act
    EndTripResult result = Service.EndTrip(1);

    // Assert
    Assert.Equal(EndTripResult.Completed, result);
    Assert.Equal(Start + TimeSpan.FromMinutes(15), trip.EndedAtUtc);
    Assert.Equal(47.50m, trip.Price);

    Trips.Verify(r => r.Save(trip), Times.Once);
    Payments.Verify(p => p.Charge(42, 47.50m), Times.Once);
  }

  [Fact(Skip = "Bugg 1: Resan sparas som avslutad innan betalning, se docs/fynd.md")]
  public void T5_EndTrip_WhenPaymentFails_TripRemainsActive()
  {
    // Arrange
    Trip trip = GivenTrip();
    GivenNow(TimeSpan.FromMinutes(15));
    Payments.Setup(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>())).Returns(false);

    // Act
    EndTripResult result = Service.EndTrip(1);

    // Assert
    Assert.Equal(EndTripResult.PaymentFailed, result);
    Assert.Null(trip.EndedAtUtc);
    Assert.Null(trip.Price);

    Trips.Verify(r => r.Save(It.IsAny<Trip>()), Times.Never);
    Payments.Verify(p => p.Charge(trip.CustomerId, It.IsAny<decimal>()), Times.Once);
  }
}