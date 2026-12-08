using CityBike.Core;

namespace CityBike.Tests;

public class InMemoryTripRepositoryTests
{
    [Fact]
    public void Add_NullTrip_ThrowsArgumentNullException()
    {
        var repository = new InMemoryTripRepository();

        Assert.Throws<ArgumentNullException>(() => repository.Add(null!));
    }

    [Fact]
    public void Save_NullTrip_ThrowsArgumentNullException()
    {
        var repository = new InMemoryTripRepository();

        Assert.Throws<ArgumentNullException>(() => repository.Save(null!));
    }
}
