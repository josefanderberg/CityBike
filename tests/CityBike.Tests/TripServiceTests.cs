using CityBike.Core;
using Moq;

namespace CityBike.Tests;

public class TripServiceTests : TripServiceTestBase
{
    // T1: Okänd resa ger TripNotFound och ingen betalning.
    [Fact]
    public void EndTrip_UnknownTrip_ReturnsTripNotFoundAndDoesNotCharge()
    {
        // Arrange
        Trips.Setup(r => r.GetById(99)).Returns((Trip?)null);

        // Act
        EndTripResult result = Service.EndTrip(99);

        // Assert
        Assert.Equal(EndTripResult.TripNotFound, result);
        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());
    }

    // T2: Redan avslutad resa ger AlreadyEnded och ingen betalning.
    [Fact]
    public void EndTrip_AlreadyEnded_ReturnsAlreadyEndedAndDoesNotCharge()
    {
        // Arrange
        var trip = GivenTrip();
        trip.EndedAtUtc = Start + TimeSpan.FromMinutes(10);
        GivenNow(TimeSpan.FromMinutes(20));

        // Act
        EndTripResult result = Service.EndTrip(TripId);

        // Assert
        Assert.Equal(EndTripResult.AlreadyEnded, result);
        Payments.Verify(p => p.Charge(It.IsAny<int>(), It.IsAny<decimal>()), Times.Never());

        Assert.Equal(Start + TimeSpan.FromMinutes(10), trip.EndedAtUtc);
        Trips.Verify(r => r.Save(It.IsAny<Trip>()), Times.Never());
    }

    // T3: Priset följer P1 till P3 för tiden mellan start och nu.
    [Theory]
    [InlineData(0, 10.00)]
    [InlineData(59, 12.50)]
    [InlineData(60, 12.50)]
    [InlineData(61, 15.00)]
    [InlineData(1080, 55.00)]
    [InlineData(6000, 250.00)]
    public void EndTrip_AfterWholeSeconds_ChargesExpectedPrice(int seconds, decimal expectedPrice)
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

    // T3: Påbörjad minut räknas även om det bara är en del av en sekund.
    [Fact]
    public void EndTrip_After60Point1Seconds_ChargesForTwoStartedMinutes()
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

    // T4: Lyckad betalning ger Completed, resan sparas med sluttid och pris, och betalning görs exakt en gång.
    [Fact]
    public void EndTrip_WhenPaymentSucceeds_CompletesTripAndChargesOnce()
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

    // T5: Misslyckad betalning ger PaymentFailed, och resan sparas inte som avslutad.
    [Fact]
    public void EndTrip_WhenPaymentFails_TripRemainsActive()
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

    // T6: Sluttid före starttid ger InvalidTrip och ingen betalning.
    [Theory]
    [InlineData(-0.5)]  // gränsvärde: en del av en sekund före start
    [InlineData(-1)]    // gränsvärde: en hel sekund före start
    [InlineData(-300)]  // långt före start: fem minuter
    public void EndTrip_WhenEndTimeIsBeforeStart_ReturnsInvalidTripAndDoesNotCharge(double secondsAfterStart)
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
