namespace CityBike.Core;

public interface ITripRepository
{
    Trip? GetById(int id);

    void Save(Trip trip);
}
