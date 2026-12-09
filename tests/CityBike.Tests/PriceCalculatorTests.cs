using CityBike.Core;

namespace CityBike.Tests;

public class PriceCalculatorTests
{
    [Fact]
    public void Calculate_NegativeDuration_ThrowsArgumentOutOfRangeException()
    {
        var calculator = new PriceCalculator();

        Assert.Throws<ArgumentOutOfRangeException>(() => calculator.Calculate(-1));
    }
}
