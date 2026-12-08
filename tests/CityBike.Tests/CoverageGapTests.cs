using CityBike.Core;

namespace CityBike.Tests;

public class CoverageGapTests
{
    [Fact]
    public void Calculate_NegativeDuration_ThrowsArgumentOutOfRangeException()
    {
        var calculator = new PriceCalculator();

        Assert.Throws<ArgumentOutOfRangeException>(() => calculator.Calculate(-1));
    }

    [Fact]
    public void SystemClock_UtcNow_ReturnsCurrentUtcTime()
    {
        var clock = new SystemClock();
        var before = DateTime.UtcNow;
        var now = clock.UtcNow;
        var after = DateTime.UtcNow;

        Assert.InRange(now, before, after);
    }
}
