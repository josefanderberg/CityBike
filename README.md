# CityBike

Backend för CityBike (.NET Web API). Grupparbete i kursen Test, verifiering och certifiering.

## Kom igång

> Fylls i när projekten är skapade. README ska beskriva exakt hur backend och tester startas.

```bash
git clone <repo-url>
cd CityBike
dotnet build
dotnet test
dotnet run --project src/CityBike.Api
```

## Struktur

```
src/CityBike.Core/   Domänklasser och tjänster (startkod)
```

## Arbetssätt

- Pusha aldrig direkt till `main`.
- Skapa en branch per uppgift, t.ex. `feature/price-calculator`.
- Öppna en pull request och låt minst en annan gruppmedlem granska innan merge.
- Alla i gruppen ska ha egna commits och minst en genomförd code review.

## Att göra

- [ ] Skapa solution, Web API-projekt och testprojekt
- [ ] `PriceCalculator` (används av `TripService` men saknas i startkoden)
- [ ] Minst två domänklasser med affärslogik
- [ ] Testsvit i xUnit eller NUnit
- [ ] Minst ett beroende mockat med Moq
- [ ] Minst ett integrationstest mot en Web API-endpoint
- [ ] Statisk kodanalys körd, fynd åtgärdade eller motiverade
- [ ] Testplan (en sida): testnivåer samt GDPR- och CE-krav
- [ ] Uppdatera "Kom igång" med exakta kommandon

## Gruppmedlemmar

- 
