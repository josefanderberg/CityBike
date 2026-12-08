# Kodanalys av CityBike

## Före
Antal varningar: 5 (3 i CityBike.Core, 2 i CityBike.Api). Analysresultat innan åtgärderna finns i docs/analys-fore.txt och docs/analys-fore-api.txt. 

## Prioritering
Regel-id: CA1062
Var: InMemoryTripRepository.cs, Add (rad 9) och Save (rad 19)
Vad det betyder: En public metod använder en parameter utan att kontrollera att den inte är null.
Beslut: Åtgärda.
Skäl: Om Add eller Save anropas med null-parameter istället för en resa, så ger det ett NullReferenceException som blir svårt att spåra till sin källa. Med ThrowIfNull stoppas anropet direkt, och den saknade parametern anges. Två tester visar beteendet.

Regel-id: CA1515
Var: FakePaymentClient.cs
Vad det betyder: Klassen behöver inte vara public utan kan göras internal.
Beslut: Åtgärda.
Skäl: Klassen används bara i API-projektet.

Regel-id: CA1852
Var: FakePaymentClient.cs
Vad det betyder: En internal klass utan barn kan göras sealed.
Beslut: Åtgärda.
Skäl: Varningen kom när klassen gjordes internal, och sealed är en ofarlig ändring.

Regel-id: CA1812
Var: FakePaymentClient.cs
Vad det betyder: En internal klass verkar aldrig skapas.
Beslut: Undertrycka med pragma runt klassen.
Skäl: Falsk varning. Analysen ser inte att klassen skapas med dependency injection.

Regel-id: CA1822
Var: PriceCalculator.cs, Calculate (rad 9)
Vad det betyder: Metoden använder inga fält i objetet, och kan därför göras static.
Beslut: Undertrycka, i .editorconfig, och bara för PriceCalculator.cs.
Skäl: Att ändra till static kräver en kedja av ändringar i både TripService.cs och i testerna. Det är inte värt mödan i nuläget.

Regel-id: CA1515
Var: Program.cs (rad 70)
Vad det betyder: Klassen behöver inte vara public utan kan göras internal.
Beslut: Undertrycka med pragma.
Skäl: Program måste vara public för att integrationstesterna ska nå den via WebApplicationFactory.

## Efter
Antal varningar: 0. Analysresultat i docs/analys-efter.txt.

## Kodtäckning
Före: 89,6% line coverage, 75% branch coverage i CityBike.Core. Lägst: SystemClock (0%) och PriceCalculator (54,5%).
Efter: 94,8% line coverage, 83,3% branch coverage, med nya tester i CoverageGapTests.cs.

## Reflektion
CA1062 var viktigast, då en NullReferenceException hade gett ett fel långt från anropet, i stället för ett tydligt fel direkt. CA1812 var minst användbar, eftersom den varnade för en klass som visst används, fast via DI. När FakePaymentClient blev internal dök två nya varningar upp, så en åtgärd kan behöva en ny analyskörning. Coverage visar vart det behövs tester, alltså kastet för negativ tid i PriceCalculator och hela SystemClock. Den säger däremot inget om huruvida testerna prövar rätt sak, och raderna som fortfarande räknas som otäckta i PriceCalculator är konstanter som används, så de räknas fel. En mätning gav dessutom en tom rapport vid ett tillfälle, så ett resultat behöver kontrolleras innan man litar på det. Analysen borde köras i CI vid varje pull request, så att varningarna syns innan koden mergas.
