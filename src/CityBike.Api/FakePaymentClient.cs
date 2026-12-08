using CityBike.Core;

namespace CityBike.Api;

// Simulerad betaltjänst – används endast för lokal utveckling.
#pragma warning disable CA1812 // Skäl: Klassen används via beroendeinjektion och behöver inte instansieras direkt.
internal sealed class FakePaymentClient : IPaymentClient
#pragma warning restore CA1812
{
  public bool Charge(int customerId, decimal amount)
  {
    return true;
  }
}