namespace CityBike.Core;

public interface IPaymentClient
{
    bool Charge(int customerId, decimal amount);
}
