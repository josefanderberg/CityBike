namespace CityBike.Core;

public interface IClock
{
    DateTime UtcNow { get; }
}
