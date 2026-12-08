# Testplan: CityBike TripService

## Syfte och omfattning
Syftet är att säkerställa att CityBike fungerar korrekt när kunden avslutar en resa. Reglerna T1-T6 ska följas, samt prisreglerna P1-P3 från systembeskrivningen om hur priserna ska räknas ut.

Det som testas är:
1. TripService.EndTrip med enhetstester, där databasen, klockan och betaltjänsten är mockade med Moq.
2. TripService tillsammans med InMemoryTripRepository och den riktiga PriceCalculator i ett integrationstest.
3. Endpointen POST /api/trips/{id}/end i API:et, genom WebApplicationFactory.

Det som INTE testas:
1. Kundappen och adminpanelen (S1, S2), som inte finns i repot.
2. Styrenheten i cykeln (S5), eftersom det är hårdvara och firmware, ej backend.
3. Den riktiga betaltjänsten (S6), vi vill inte att riktiga pengar ska dras så betaltjänsten ersätts av mockar och fakes.
4. SQL Server-databasen (S4), ersätts av InMemoryTripRepository som håller resorna i minnet medan testerna körs.

## Risker

| Risk | Sannolikhet | Konsekvens | Värde | Motivering |
|---|---:|---:|---:|---|
| Fel belopp debiteras | 2 | 3 | 6 | Prisfel drabbar kunden direkt. |
| Resa avslutas vid misslyckad betalning | 2 | 3 | 6 | Kunden kan inte försöka betala igen. |
| Dubbel avslutning av resa | 2 | 2 | 4 | Kan ge fel status eller dubbel debitering. |
| Obehörigt anrop till endpointen | 1 | 3 | 3 | Ett känt rese-id kan räcka för att avsluta en resa. |
| Riktiga personuppgifter i testdata | 1 | 3 | 3 | Testdata får inte exponera personuppgifter i repot. |

## Testnivåer och verktyg

Vi testar på två nivåer och lägger mest tid där risken är störst: betalning och pris.

- **Enhetstester (Core).** `TripService` och `PriceCalculator` testas med xUnit i `tests/CityBike.Tests`. Repository, betalning och klocka ersätts med Moq (`ITripRepository`, `IPaymentClient`, `IClock`), så att tid och betalresultat går att styra. Reglerna T1 till T6 prövas här, via en gemensam testbas.
- **Integrationstester.** `TripServiceIntegrationTests` kör `TripService` tillsammans med `InMemoryTripRepository` och den riktiga `PriceCalculator`, med bara betalning och klocka ersatta. `tests/CityBike.Api.Tests` anropar `POST /api/trips/{id}/end` med `WebApplicationFactory` och kontrollerar statuskoderna 200, 404 och 409. API-testerna använder det minnesbaserade repositoryt och `FakePaymentClient`, så ingen riktig betalning görs. Eftersom `FakePaymentClient` alltid lyckas prövas betalningsfel (T5) endast på enhetsnivå, där Moq styr resultatet.
- **System- och acceptanstester.** Görs inte automatiskt. Scenariot "avsluta en resa" kan köras för hand med kommandona i README.

Verktyg: xUnit, Moq och `WebApplicationFactory`. Båda testprojekten körs med `dotnet test`.

## Spårbarhet

| Regel | Testfall |
|---|---|
| T1 | `EndTrip_UnknownTrip_ReturnsTripNotFoundAndDoesNotCharge` |
| T2 | `EndTrip_AlreadyEnded_ReturnsAlreadyEndedAndDoesNotCharge` |
| T3 | `T3_EndTrip_AfterWholeSeconds_ChargesExpectedPrice`; `T3_EndTrip_After60Point1Seconds_ChargesForTwoStartedMinutes` |
| T4 | `T4_EndTrip_WhenPaymentSucceeds_CompletesTripAndChargesOnce` |
| T5 | `T5_EndTrip_WhenPaymentFails_TripRemainsActive` |
| T6 | `T6_EndTrip_WhenEndTimeIsBeforeStart_ReturnsInvalidTripAndDoesNotCharge` |

## Miljö och data

## Roller och tidplan

| Person | Ansvar |
|---|---|
| John Sjödin | Gemensam testbas, T1 och T2, testplan, statisk kodanalys |
| Nicolina Wegert | T3 (prisgränser), rättning av T3-felet |
| Sandra Jonsson | API och integrationstester för endpointen, T4 och T5, `docs/fynd.md`, rättning av T5-felet |
| Josef Anderberg | T6 och integrationstester för `TripService`, rättning av T6-felet |

Alla har granskat minst en PR av en annan gruppmedlem.

**Tidplan**

- Tisdag 8/12: återstående tester och PR:er klara, granskade och mergade.
- Onsdag 9/12: fynden rättas (lektion 7) och `main` fryses. Genomgång inför redovisningen.
- Torsdag 10/12: muntlig redovisning och inlämning.

## Regelverk

## Kriterier för klart
Ingångskriterier:

1. Projektet bygger utan build errors.
2. Alla i gruppen har klonat repot och kan köra testerna lokalt.

Utgångskriterier:

1. Varje regel T1-T6 har minst ett testfall (se Spårbarhet).
2. dotnet test är grönt. Varje test med Skip pekar på ett fynd i docs/fynd.md.
3. Fynden är rättade onsdag 9/12, och testerna till dem går igenom utan Skip.
4. Statisk kodanalys är körd och fynden är åtgärdade eller motiverade i docs/kodanalys.md.
5. Alla ändringar har kommit in på main-branchen via en granskad PR.
6. Alla i gruppen har granskat minst en PR av en annan gruppmedlem.
