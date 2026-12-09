# Kodanalys av CityBike

## Före
Antal varningar: 5 (3 i CityBike.Core, 2 i CityBike.Api). Analysresultat innan åtgärderna finns i docs/analys-fore.txt och docs/analys-fore-api.txt.

## Åtgärdade
Analysen gjordes 8/12, före lektion 7, och hittade fem varningar. Av de fem varningarna åtgärdades tre (CA1062 på två ställen och CA1515 för FakePaymentClient), och två undertrycktes med motivering. Åtgärden gav dock två nya varningar, CA1852 och CA1812, varav en åtgärdades och en undertrycktes, och därför fanns det till slut inte fler än totalt fyra varningar som åtgärdades.

Regel-id: CA1062
Var: InMemoryTripRepository.cs, Add (rad 9) och Save (rad 19)
Vad som ändrades: ArgumentNullException.ThrowIfNull(trip) först i båda metoderna. Ett anrop med null stoppas direkt och anger vilken parameter som saknas, i stället för ett NullReferenceException längre in. Två tester visar beteendet.

Regel-id: CA1515
Var: FakePaymentClient.cs (rad 6)
Vad som ändrades: Klassen gjordes internal, eftersom den bara används i API-projektet.

Regel-id: CA1852
Var: FakePaymentClient.cs
Vad som ändrades: Klassen gjordes sealed. Varningen kom när klassen blev internal.

## Undertryckta eller planerade
Regel-id: CA1812
Var: FakePaymentClient.cs
Skäl: Falsk varning. Analysen ser inte att klassen skapas med dependency injection. Undertryckt med pragma runt klassen.

Regel-id: CA1822
Var: PriceCalculator.cs, Calculate (rad 9)
Skäl: Att ändra till static kräver en kedja av ändringar i både TripService.cs och i testerna. Det är inte värt mödan i nuläget. Undertryckt i .editorconfig, bara för PriceCalculator.cs.

Regel-id: CA1515
Var: Program.cs (rad 70)
Skäl: Program måste vara public för att integrationstesterna ska nå den via WebApplicationFactory. Undertryckt med pragma.

## Efter
Antal varningar: 0. Analysresultat i docs/analys-efter.txt. Analysen kördes igen efter rättningarna av fynden på lektionen 9/12, fortfarande 0 varningar.

## Beroenden
Resultat av dotnet list package --vulnerable: inga sårbara paket i något av de fyra projekten (CityBike.Core, CityBike.Api, CityBike.Tests, CityBike.Api.Tests).

## Kodtäckning
Före: 89,6% line coverage, 75% branch coverage i CityBike.Core. Lägst: SystemClock (0%) och PriceCalculator (54,5%).
Efter: 94,8% line coverage, 83,3% branch coverage, med nya tester i PriceCalculatorTests.cs och SystemClockTests.cs.

## Reflektion
CA1062 var viktigast, då en NullReferenceException hade gett ett fel långt från anropet, i stället för ett tydligt fel direkt. CA1812 var minst användbar, eftersom den varnade för en klass som visst används, fast via DI. När FakePaymentClient blev internal dök två nya varningar upp, så en åtgärd kan behöva en ny analyskörning. Coverage visar vart det behövs tester, alltså kastet för negativ tid i PriceCalculator och hela SystemClock. Den säger däremot inget om huruvida testerna prövar rätt sak, och raderna som fortfarande räknas som otäckta i PriceCalculator är konstanter som används, så de räknas fel. En mätning gav dessutom en tom rapport vid ett tillfälle, så ett resultat behöver kontrolleras innan man litar på det. Analysen borde köras i CI vid varje pull request, så att varningarna syns innan koden mergas.
