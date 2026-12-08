namespace CityBike.Core;

public class InMemoryTripRepository : ITripRepository
{
    private readonly Dictionary<int, Trip> _trips = new();

    public void Add(Trip trip)
    {
        ArgumentNullException.ThrowIfNull(trip);
        _trips[trip.Id] = trip;
    }

    public Trip? GetById(int id)
    {
        return _trips.TryGetValue(id, out Trip? trip) ? trip : null;
    }

    public void Save(Trip trip)
    {
        ArgumentNullException.ThrowIfNull(trip);
        _trips[trip.Id] = trip;
    }
}
