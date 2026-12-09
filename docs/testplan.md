# Testplan: CityBike TripService

## Syfte och omfattning
Planen ska visa att `TripService.EndTrip` och endpointen `POST /api/trips/{id}/end` följer reglerna T1-T6 och prisreglerna P1-P3.

Det som medvetet inte testas:
- Kundappen och adminpanelen (S1, S2), som inte finns i repot.
- Styrenheten i cykeln (S5), som är hårdvara.
- Den riktiga betaltjänsten (S6), som ersätts av mockar och fakes.
- SQL Server-databasen (S4), som ersätts av `InMemoryTripRepository`.

## Risker

| Risk | Sannolikhet | Konsekvens | Värde | Motivering |
|---|---:|---:|---:|---|
| Fel belopp debiteras | 2 | 3 | 6 | Prisfel drabbar kunden direkt. |
| Resa avslutas vid misslyckad betalning | 2 | 3 | 6 | Kunden kan inte betala igen. |
| Dubbel avslutning av resa | 2 | 2 | 4 | Kan ge dubbel debitering. |
| Obehörigt anrop till endpointen | 1 | 3 | 3 | Ett känt rese-id kan räcka. |
| Riktiga personuppgifter i testdata | 1 | 3 | 3 | Repot är publikt. |

## Testnivåer och verktyg
Mest tid läggs på betalning och pris, där risken är störst.

- **Enhetstester** med xUnit i `tests/CityBike.Tests` prövar T1-T6. Moq ersätter repository, betaltjänst och klocka, så att tid och betalresultat går att styra.
- **Integrationstester.** `TripServiceIntegrationTests` kör `TripService` med `InMemoryTripRepository` och riktig `PriceCalculator`. `tests/CityBike.Api.Tests` anropar endpointen med `WebApplicationFactory` och kontrollerar 200, 404 och 409.
- **Systemtest** görs bara för hand, med kommandona i README.

## Spårbarhet

| Regel | Testfall |
|---|---|
| T1 | `EndTrip_UnknownTrip_ReturnsTripNotFoundAndDoesNotCharge` |
| T2 | `EndTrip_AlreadyEnded_ReturnsAlreadyEndedAndDoesNotCharge` |
| T3 | `T3_EndTrip_AfterWholeSeconds_ChargesExpectedPrice`; `T3_EndTrip_After60Point1Seconds_ChargesForTwoStartedMinutes` |
| T4 | `T4_EndTrip_WhenPaymentSucceeds_CompletesTripAndChargesOnce` |
| T5 | `T5_EndTrip_WhenPaymentFails_TripRemainsActive`; `EndTrip_PaymentFailsThenSucceeds_ReturnsPaymentFailedThenCompleted` |
| T6 | `T6_EndTrip_WhenEndTimeIsBeforeStart_ReturnsInvalidTripAndDoesNotCharge` |

## Miljö och data
Testerna körs lokalt med .NET 10, ett projekt i taget: `dotnet test tests/CityBike.Tests` och `dotnet test tests/CityBike.Api.Tests`. Ingen databas, inget nätverk och ingen riktig betaltjänst behövs. I `TripServiceIntegrationTests` står klockan fast, så att priset blir detsamma varje gång.

All testdata är påhittad och består bara av id-nummer, till exempel kund-id 42 och resa-id 1. Inga namn, e-postadresser eller personnummer används.

## Roller och tidplan

| Person | Ansvar |
|---|---|
| John Sjödin | Testbas, T1 och T2, testplan, kodanalys |
| Nicolina Wegert | T3 och rättning av T3 |
| Sandra Jonsson | API-tester, T4 och T5, `docs/fynd.md`, rättning av T5 |
| Josef Anderberg | T6, integrationstester för `TripService`, rättning av T6 |

**Tidplan:** testerna klara 8/12, fynden rättade 9/12 (lektion 7), redovisning 10/12.

## Regelverk

| Regel | Tekniskt val | Bevis |
|---|---|---|
| GDPR art. 5.1 c, uppgiftsminimering | Betaltjänsten får bara kund-id och belopp. | T4-testet kontrollerar att `Charge(42, 47.50m)` anropas exakt en gång. |
| CE-märkning (radioutrustningsdirektivet, EN 15194, batteriförordningen) | Gäller cykeln och styrenheten (S5), som inte finns i repot. Vi påstår inte att de uppfyller kraven. | Avgränsningen under Syfte och omfattning. |
| Cyber Resilience Act, sårbara komponenter | NuGet-paketen kontrolleras mot kända sårbarheter. | `dotnet list <projekt> package --vulnerable --include-transitive` gav inga träffar i de fyra projekten 8/12. |

## Kriterier för klart
Ingång: projektet bygger och alla i gruppen kan köra testerna lokalt.

Utgång:
1. Varje regel T1-T6 har minst ett testfall i Spårbarhet.
2. Fynden i `docs/fynd.md` är rättade och båda testprojekten är gröna utan Skip.
3. Kodanalysens fynd är åtgärdade eller motiverade i `docs/kodanalys.md`.
4. Alla ändringar har gått in på `main` via en granskad PR. Avvikelse: PR #7 och #8 slogs ihop utan granskning.
5. Alla har granskat minst en PR av en annan gruppmedlem.
