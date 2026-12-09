# Fynd vid testning av CityBike

Nya fynd läggs längst ned i filen. Hämta main först för att undvika konflikter.

## Bugg 1 – Resan avslutas trots misslyckad betalning

- **Id:** Bugg 1
- **Regel:** T5
- **Hittat av:** Sandra, med testet `T5_EndTrip_WhenPaymentFails_TripRemainsActive`
- **Allvar:** Hög. Det rör betalning, och kunden kan inte försöka betala igen.
- **Status:** Rättad i `TripService.EndTrip`. T5 och integrationstestet `EndTrip_PaymentFailsThenSucceeds_ReturnsPaymentFailedThenCompleted` körs utan `Skip`.

**Förväntat resultat:** Om betalningen misslyckas ska resan fortfarande vara pågående. Kunden ska kunna försöka igen.

**Faktiskt resultat:** `EndedAtUtc` får ett värde trots att betalningen inte lyckades.

**Felmeddelande:**

```text
Assert.Null() Failure: Value of type 'Nullable<DateTime>' has a value
Expected: null
Actual:   2026-12-09T10:15:00.0000000Z
```

**Orsak:** `TripService.EndTrip()` markerar resan som avslutad och sparar den innan betalningen genomförs.

**Konsekvens:** Resan betraktas som avslutad även när betalningen misslyckas. Det förhindrar ett nytt betalningsförsök via samma metod. Via API:et får klienten 402 vid det första försöket, men ett nytt försök ger 409 (`AlreadyEnded`) och ingen ny betalning görs.

**Föreslagen rättning:** Betalningen ska genomföras först. Resan ska bara markeras som avslutad och sparas när betalningen har lyckats.

## Bugg 2: Sluttid före starttid ger inte InvalidTrip

- **Id:** Bugg 2
- **Regel:** T6
- **Hittat av:** Josef, med testet `T6_EndTrip_WhenEndTimeIsBeforeStart_ReturnsInvalidTripAndDoesNotCharge`
- **Allvar:** Hög. Kunden kan debiteras för en resa som inte är möjlig, och i övriga fall kraschar anropet.
- **Status:** Rättad. Testet körs utan `Skip`.

**Förväntat resultat:** När sluttiden ligger före starttiden ska `EndTrip` svara `InvalidTrip`, och ingen betalning ska göras.

**Faktiskt resultat:**

- 1 sekund och 300 sekunder före start: `EndTrip` kastar ett undantag i stället för att svara `InvalidTrip`.
- 0,5 sekunder före start: `EndTrip` försöker ta betalt. Med en betaltjänst som lyckas blir resultatet `Completed`, och kunden debiteras 10 kr.

**Felmeddelande:**

```text
System.ArgumentOutOfRangeException : Tiden får inte vara negativ. (Parameter 'seconds')
```

```text
Assert.Equal() Failure: Values differ
Expected: InvalidTrip
Actual:   PaymentFailed
```

**Orsak:** `TripService.EndTrip()` kontrollerar inte att sluttiden ligger efter starttiden innan priset räknas ut. Stackspåret visar att den negativa tiden skickas vidare till `PriceCalculator.Calculate`. En del av en sekund före start behandlas som 0 sekunder, så att upplåsningsavgiften tas ut.

**Konsekvens:** Via API:et svarar `POST /api/trips/{id}/end` med 500 Internal Server Error i stället för 400 Bad Request när sluttiden är en sekund eller mer före start. Precis före start debiteras kunden för en resa som inte kan ha ägt rum. Statuskoden och beloppet är kontrollerade med tillfälliga tester som inte ligger i repot.

**Rättning:** `TripService.EndTrip()` jämför nu sluttiden med starttiden direkt efter att klockan har lästs. Ligger sluttiden före starttiden svarar metoden `InvalidTrip`, innan priset räknas ut och innan någon betalning görs. I API:et ger `InvalidTrip` svaret 400 Bad Request.

## Bugg 3 – Sekundbråk räknas inte som påbörjad minut

- **Id:** Bugg 3
- **Regel:** T3
- **Hittat av:** Nicolina, med testet `T3_EndTrip_After60Point1Seconds_ChargesForTwoStartedMinutes`
- **Allvar:** Hög. Fel pris kan beräknas och debiteras för en resa.
- **Status:** Rättad i PR #12. Testet körs utan `Skip`.

**Förväntat resultat:** En resa som är 60,1 sekunder lång har påbörjat två minuter och ska kosta 15,00 kr.

**Faktiskt resultat:** Resan beräknas som 60 sekunder och kostar 12,50 kr.

**Orsak:** `TripService.EndTrip()` omvandlar tidsdifferensen till `int` innan priset beräknas. Då försvinner tiondelen av en sekund.

**Konsekvens:** Resor som passerar en minutgräns med en del av en sekund kan få för lågt pris.

**Rättning:** `TripService.EndTrip()` avrundar nu tidsdifferensen uppåt till en hel sekund innan priset beräknas. Då räknas varje sekundbråk som en påbörjad minut.

---

**Notering om testnamnen:** Testerna döptes om 9/12, när testfilerna städades upp. T-prefixet togs bort, till exempel `T5_EndTrip_WhenPaymentFails_TripRemainsActive` som nu heter `EndTrip_WhenPaymentFails_TripRemainsActive`. Namnen ovan är de som testerna hade när fynden gjordes. De nuvarande namnen finns i testplanens avsnitt Spårbarhet.