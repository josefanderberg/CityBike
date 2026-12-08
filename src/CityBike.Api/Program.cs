using CityBike.Api;
using CityBike.Core;

var builder = WebApplication.CreateBuilder(args);

// OpenAPI
builder.Services.AddOpenApi();

// Registrera beroenden
builder.Services.AddSingleton<InMemoryTripRepository>();

builder.Services.AddSingleton<ITripRepository>(sp =>
    sp.GetRequiredService<InMemoryTripRepository>());

builder.Services.AddSingleton<IPaymentClient, FakePaymentClient>();
builder.Services.AddSingleton<IClock, SystemClock>();
builder.Services.AddSingleton<PriceCalculator>();
builder.Services.AddTransient<TripService>();

var app = builder.Build();

// Lägg till en testresa endast i utvecklingsmiljö
if (app.Environment.IsDevelopment())
{
    var repository = app.Services.GetRequiredService<InMemoryTripRepository>();

    repository.Add(new Trip
    {
        Id = 1,
        BikeId = 101,
        CustomerId = 1,
        StartedAtUtc = DateTime.UtcNow.AddMinutes(-15)
    });
}
// Kontrollera att API:et fungerar
app.MapGet("/api/health", () =>
{
    return Results.Ok(new
    {
        status = "OK",
        service = "CityBike API"
    });
});

// Avsluta en cykelresa
app.MapPost("/api/trips/{id:int}/end", (int id, TripService service) =>
{
    EndTripResult result = service.EndTrip(id);

    var body = new
    {
        tripId = id,
        result = result.ToString()
    };

    return result switch
    {
        EndTripResult.Completed => Results.Ok(body),
        EndTripResult.TripNotFound => Results.NotFound(body),
        EndTripResult.AlreadyEnded => Results.Conflict(body),
        EndTripResult.PaymentFailed => Results.Json(body, statusCode: StatusCodes.Status402PaymentRequired),
        EndTripResult.InvalidTrip => Results.BadRequest(body),
        _ => Results.StatusCode(StatusCodes.Status500InternalServerError)
    };
});

app.Run();

// Gör Program tillgänglig för integrationstester
#pragma warning disable CA1515 // Skäl: Som ovan, Program måste ses av testprojektet
public partial class Program { }
#pragma warning restore CA1515