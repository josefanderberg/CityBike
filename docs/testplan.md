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
| T3 | `EndTrip_AfterWholeSeconds_ChargesExpectedPrice`; `EndTrip_After60Point1Seconds_ChargesForTwoStartedMinutes` |
| T4 | `EndTrip_WhenPaymentSucceeds_CompletesTripAndChargesOnce` |
| T5 | `EndTrip_WhenPaymentFails_TripRemainsActive` |
| T6 | `EndTrip_WhenEndTimeIsBeforeStart_ReturnsInvalidTripAndDoesNotCharge` |

## Miljö och data

Testerna körs lokalt med .NET 10, ett projekt i taget: `dotnet test tests/CityBike.Tests` och `dotnet test tests/CityBike.Api.Tests`. Repot har ingen lösningsfil, så `dotnet test` i roten fungerar inte. Ingen databas, inget nätverk och ingen riktig betaltjänst behövs, och resorna ligger i minnet. I enhetstesterna styrs betalning och klocka med Moq, och integrationstesterna för `TripService` använder enkla fakes. Där står klockan fast på 9/12 2026 kl. 10.00 UTC, så att pristesterna ger samma svar varje gång. API-testerna använder API:ets egna registreringar: `FakePaymentClient`, som alltid godkänner betalningen, och systemklockan.

All testdata är påhittad, utan namn, e-post eller personnummer. Core-testerna använder kund-id 42, cykel-id 7 och resa-id 1. API-testerna använder testresan som API:et lägger in i utvecklingsmiljön (resa-id 1, kund-id 1, cykel-id 101).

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

| Regel | Tekniskt val | Bevis |
|---|---|---|
| GDPR art. 5.1 c, uppgiftsminimering | Betaltjänsten får bara kund-id och belopp, inga namn eller kortuppgifter. | `EndTrip_WhenPaymentSucceeds_CompletesTripAndChargesOnce` kontrollerar att `Charge(42, 47.50m)` anropas exakt en gång. |
| CE-märkning (radioutrustningsdirektivet, EN 15194, batteriförordningen) | Gäller cykeln och styrenheten (S5), som inte finns i repot. Vi testar dem inte och påstår inte att de uppfyller kraven. | Avgränsningen under Syfte och omfattning. |
| Cyber Resilience Act, kända sårbarheter i komponenter | Vi kontrollerar NuGet-paketen mot kända sårbarheter. | `dotnet list <projekt> package --vulnerable --include-transitive` gav inga träffar i något av de fyra projekten 8/12. |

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

## Resultat

Antal tester per nivå:

- 18 enhetstester (TripService 14, InMemoryTripRepository 2, PriceCalculator 1, SystemClock 1)
- 2 integrationstester för TripService
- 3 integrationstester för API:et

Totalt: 23 tester, alla godkända utan `Skip`.

Fynd: totalt 3, rättade 3.

Kodanalys: 5 varningar före och 0 efter.

Kodtäckning: 95,3 % line coverage och 92,9 % branch coverage i CityBike.Core.

Avvikelser från planen, och varför:

- Kodanalysen gjordes före lektion 7, så fyra fynd åtgärdades i stället för fem.
- Testerna döptes om och samlades den 9/12, så spårbarhetstabellen uppdaterades med de nya testnamnen.
- Testplanen är längre än 700 ord eftersom den utökades med risker, spårbarhet, miljö, regelverk och resultat.
- Utgångskriterium 5 är inte helt uppfyllt: PR #7 och #8 mergades utan granskning. De innehöll endast dokumentändringar och ingen kod. README:n ändrades dessutom direkt på main utan PR.
