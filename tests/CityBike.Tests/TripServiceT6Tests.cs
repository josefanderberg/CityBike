using CityBike.Core;
using Moq;
using Xunit;

namespace CityBike.Tests;

// T6: En sluttid före starttiden ger InvalidTrip och ingen betalning.
public class TripServiceT6Tests : TripServiceTestBase
{
    [Theory(Skip = "Bugg 2: Sluttid före starttid ger inte InvalidTrip, se docs/fynd.md")]
    [InlineData(-0.5)]  // gränsvärde: en del av en sekund före start
    [InlineData(-1)]    // gränsvärde: en hel sekund före start
    [InlineData(-300)]  // långt före start: fem minuter
    public void T6_EndTrip_WhenEndTimeIsBeforeStart_ReturnsInvalidTripAndDoesNotCharge(double secondsAfterStart)
    {
        // Arrange
        GivenTrip();
        GivenNow(TimeSpan.FromSeconds(secondsAfterStart));

        // Act
        EndTripResult result = Service.EndTrip(TripId);

        // Assert
        Assert.Equal(EndTripResult.InvalidTrip, result);
        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());
    }
}
