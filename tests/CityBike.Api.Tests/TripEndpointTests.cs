using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CityBike.Api.Tests;

public class TripEndpointTests : IDisposable
{
  private readonly WebApplicationFactory<Program> _factory;
  private readonly HttpClient _client;

  public TripEndpointTests()
  {
    _factory = new WebApplicationFactory<Program>();
    _client = _factory.CreateClient();
  }

  public void Dispose()
  {
    _client.Dispose();
    _factory.Dispose();
  }
  [Fact]
  public async Task EndTrip_WhenTripDoesNotExist_ReturnsTripNotFound()
  {
    // Arrange
    int tripId = 999;

    // Act
    HttpResponseMessage response =
        await _client.PostAsync($"/api/trips/{tripId}/end", null);

    // Assert
    Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);

    var result = await response.Content.ReadFromJsonAsync<EndTripResponse>();

    Assert.NotNull(result);
    Assert.Equal(tripId, result.TripId);
    Assert.Equal("TripNotFound", result.Result);
  }

  [Fact]
  public async Task EndTrip_WhenTripExists_ReturnsCompleted()
  {
    // Arrange
    int tripId = 1;

    // Act
    HttpResponseMessage response =
        await _client.PostAsync($"/api/trips/{tripId}/end", null);

    // Assert
    Assert.Equal(HttpStatusCode.OK, response.StatusCode);

    var result = await response.Content.ReadFromJsonAsync<EndTripResponse>();

    Assert.NotNull(result);
    Assert.Equal(tripId, result.TripId);
    Assert.Equal("Completed", result.Result);
  }

  [Fact]
  public async Task EndTrip_WhenTripAlreadyEnded_ReturnsAlreadyEnded()
  {
    // Arrange
    int tripId = 1;

    // Act
    HttpResponseMessage firstResponse =
        await _client.PostAsync($"/api/trips/{tripId}/end", null);

    HttpResponseMessage secondResponse =
        await _client.PostAsync($"/api/trips/{tripId}/end", null);

    // Assert
    Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
    Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);

    var firstResult =
        await firstResponse.Content.ReadFromJsonAsync<EndTripResponse>();

    var secondResult =
        await secondResponse.Content.ReadFromJsonAsync<EndTripResponse>();

    Assert.NotNull(firstResult);
    Assert.NotNull(secondResult);

    Assert.Equal("Completed", firstResult.Result);
    Assert.Equal("AlreadyEnded", secondResult.Result);
  }
  private record EndTripResponse(int TripId, string Result);
}