using CityBike.Core;
using Moq;

namespace CityBike.Tests;

public class TripServiceT3Tests : TripServiceTestBase
{
  [Theory]
  [InlineData(0, 10.00)]
  [InlineData(59, 12.50)]
  [InlineData(60, 12.50)]
  [InlineData(61, 15.00)]
  [InlineData(1080, 55.00)]
  [InlineData(6000, 250.00)]
  public void T3_EndTrip_AfterWholeSeconds_ChargesExpectedPrice(int seconds, decimal expectedPrice)
  {
    // Arrange
    Trip trip = GivenTrip();
    GivenNow(TimeSpan.FromSeconds(seconds));
    Payments.Setup(p => p.Charge(trip.CustomerId, It.IsAny<decimal>())).Returns(true);

    // Act
    EndTripResult result = Service.EndTrip(TripId);

    // Assert
    Assert.Equal(EndTripResult.Completed, result);
    Assert.Equal(expectedPrice, trip.Price);
    Payments.Verify(p => p.Charge(trip.CustomerId, expectedPrice), Times.Once);
  }

  [Fact(Skip = "Bugg 3: Del av sekund tappas före prisberäkning, se docs/fynd.md")]
  public void T3_EndTrip_After60Point1Seconds_ChargesForTwoStartedMinutes()
  {
    // Arrange
    Trip trip = GivenTrip();
    GivenNow(TimeSpan.FromSeconds(60.1));
    Payments.Setup(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>())).Returns(true);

    // Act
    EndTripResult result = Service.EndTrip(TripId);

    // Assert
    Assert.Equal(EndTripResult.Completed, result);
    Assert.Equal(15.00m, trip.Price);
    Payments.Verify(p => p.Charge(trip.CustomerId, 15.00m), Times.Once);
  }
}
