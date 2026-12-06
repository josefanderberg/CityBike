# Fynd vid testning av CityBike

## T5 – Resan avslutas trots misslyckad betalning

**Test:** `T5_EndTrip_WhenPaymentFails_TripRemainsActive`

**Förväntat resultat:** Om betalningen misslyckas ska resan fortfarande vara pågående. Kunden ska kunna försöka igen.

**Faktiskt resultat:** Testet misslyckades eftersom `EndedAtUtc` fick ett värde trots att betalningen inte lyckades.

**Felmeddelande:**

```text
Assert.Null() Failure: Value of type 'Nullable<DateTime>' has a value
Expected: null
Actual:   2026-12-09T10:15:00.0000000Z
```

**Orsak:** `TripService.EndTrip()` markerar resan som avslutad och sparar den innan betalningen genomförs.

**Konsekvens:** Resan betraktas som avslutad även när betalningen misslyckas. Det förhindrar ett nytt betalningsförsök via samma metod.
Via API:et får klienten 402 vid det första försöket, men ett nytt försök ger 409 (AlreadyEnded) och ingen ny betalning görs.

**Föreslagen rättning:** Betalningen ska genomföras först. Resan ska bara markeras som avslutad och sparas när betalningen har lyckats.

**Status:** Felet är upptäckt och dokumenterat. Rättning återstår.
