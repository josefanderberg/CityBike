# CityBike

Backend för CityBike (.NET Web API). Grupparbete i kursen Test, verifiering och certifiering.

## Kom igång

### Förutsättningar

- .NET 10 SDK
- Git
- Valfri utvecklingsmiljö, exempelvis Visual Studio eller VS Code

### Hämta projektet

```bash
git clone https://github.com/josefanderberg/CityBike.git
cd CityBike
```

### Bygg projektet

```bash
dotnet build src/CityBike.Api
```

### Starta API:et

```bash
dotnet run --project src/CityBike.Api
```

API:et startar lokalt. Terminalen visar vilken adress det använder, exempelvis:

`http://localhost:5124`

### Testa API:et

Kontrollera att API:et fungerar genom att öppna följande adress i webbläsaren:

`http://localhost:5124/api/health`

Förväntat svar:

```json
{
  "status": "OK",
  "service": "CityBike API"
}
```

### Avsluta en cykelresa

API:et har en endpoint för att avsluta cykelresor:

`POST /api/trips/{id}/end`

I utvecklingsmiljön skapas automatiskt en testresa med ID 1.

Testa att avsluta den genom att köra följande i PowerShell:

```powershell
Invoke-RestMethod -Uri "http://localhost:5124/api/trips/1/end" -Method Post
```

Förväntat resultat vid första anropet:

```text
tripId result
------ ---------
     1 Completed
```

Endpointen svarar med följande statuskoder:

| Resultat        | Statuskod                 |
| --------------- | ------------------------- |
| `Completed`     | 200 OK                    |
| `TripNotFound`  | 404 Not Found             |
| `AlreadyEnded`  | 409 Conflict              |
| `PaymentFailed` | 402 Payment Required      |
| `InvalidTrip`   | 400 Bad Request           |

`Invoke-RestMethod` visar ett fel vid statuskoderna 4xx. I PowerShell 7 kan du lägga till `-SkipHttpErrorCheck` för att se svaret.

### Kör integrationstesterna

Stoppa API:et med Ctrl + C om det körs.

Kör sedan:

```bash
dotnet test tests/CityBike.Api.Tests
```

Testprojektet använder xUnit och Microsoft.AspNetCore.Mvc.Testing.

Följande tre integrationstester finns:

1. Avsluta en resa som inte finns (`TripNotFound`).
2. Avsluta en pågående resa (`Completed`).
3. Försöka avsluta en redan avslutad resa (`AlreadyEnded`).

Alla tre testerna är godkända.

### Kör enhetstesterna

```bash
dotnet test tests/CityBike.Tests
```

Projektet har enhetstester för reglerna T1-T6, där repository, klocka och betaltjänst ersätts med Moq. Det har också två integrationstester som kör `TripService` med det riktiga `InMemoryTripRepository` och den riktiga `PriceCalculator`.

Alla tester är godkända och inget test är överhoppat (`Skip`).

## Struktur

```text
CityBike/
├── src/
│   ├── CityBike.Core/
│   │   Domänklasser, tjänster och affärslogik
│   │
│   └── CityBike.Api/
│       Web API, endpoints och simulerad betaltjänst
│
└── tests/
    ├── CityBike.Api.Tests/
    │   Integrationstester med xUnit
    │
    └── CityBike.Tests/
        Enhetstester med xUnit och Moq
```

## Viktigt om testdata

API:et använder `InMemoryTripRepository`, vilket innebär att resorna lagras i minnet.

I utvecklingsmiljön skapas en testresa med ID 1 när API:et startar.

När API:et stängs av försvinner informationen. Vid nästa start skapas testresan på nytt.

Betalningarna hanteras av `FakePaymentClient`, som simulerar en lyckad betalning. Inga riktiga pengar dras.

Detta är en lösning för utveckling och testning, inte för produktion.

## Viktigt om TripService

`TripService.cs` innehöll tre avsiktligt inlagda fel som ingick i kursens testuppgift. Vi hittade dem med tester som skrevs utifrån reglerna T3, T5 och T6.

Felen beskrivs i `docs/fynd.md` och är rättade i PR #12 (T3), #13 (T5) och #14 (T6).

Ändra inte affärslogiken utan att först diskutera det i gruppen.

## Arbetssätt

- Pusha aldrig direkt till `main`.
- Skapa en branch per uppgift, exempelvis `feature/price-calculator`.
- Öppna en pull request och låt minst en annan gruppmedlem granska innan merge.
- Alla i gruppen ska ha egna commits och minst en genomförd code review.

## Att göra

- [x] Projektstruktur med Core, Api och två testprojekt. Repot har ingen solution-fil, så projekten byggs och testas var för sig (se Kom igång)
- [x] Skapa Web API-projekt
- [x] Skapa `PriceCalculator`
- [x] Minst två domänklasser med affärslogik (`PriceCalculator` och `TripService`)
- [x] Skapa testprojekt med xUnit
- [x] Minst ett beroende mockat med Moq
- [x] Minst ett integrationstest mot en Web API-endpoint
- [x] Statisk kodanalys körd, fynd åtgärdade eller motiverade (`docs/kodanalys.md`)
- [x] Testplan (en sida): testnivåer samt GDPR- och CE-krav (`docs/testplan.md`)
- [x] Uppdatera "Kom igång" med exakta kommandon

## Gruppmedlemmar

Nicolina Wegert, John Sjödin, Sandra Jonsson och Josef Anderberg
