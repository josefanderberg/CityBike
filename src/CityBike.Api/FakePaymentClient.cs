using CityBike.Core;

namespace CityBike.Api;

// Simulerad betaltjänst – används endast för lokal utveckling.
internal class FakePaymentClient : IPaymentClient
{
  public bool Charge(int customerId, decimal amount)
  {
    return true;
  }
}