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

## Testnivåer och verktyg

## Spårbarhet

## Miljö och data

## Roller och tidplan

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
