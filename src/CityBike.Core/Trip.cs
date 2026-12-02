namespace CityBike.Core;

public class Trip
{
    public int Id { get; set; }
    public int BikeId { get; set; }
    public int CustomerId { get; set; }
    public DateTime StartedAtUtc { get; set; }
    public DateTime? EndedAtUtc { get; set; }
    public decimal? Price { get; set; }
}
