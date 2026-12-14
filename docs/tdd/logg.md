# TDD-logg

## KRAV-04 – dubbelanmälan

| Steg | Test | Resultat |
|---|---|---|
| RED | RegisterPlayerAsync_WhenPlayerAlreadyRegistered_ReturnsAlreadyRegistered | Failed: Expected: AlreadyRegistered, Actual: Success |
| GREEN | samma test | Passed: Lade till en if-sats som kontrollerar om spelaren redan är registrerad och returnerar AlreadyRegistered om så är fallet. |
| REFACTOR | – | Inga ändringar behövdes. |

## KRAV-05 Maximalt 16 spelare

| Steg | Test | Resultat |
|---|---|---|
| RED | RegisterPlayerAsync_WhenTournamentIsFull_Returntournamentfull | Failed Expected: TournamentFull, Actual:   Success |
| GREEN | samma test | Passed: Lade till en variable för registrationcount och implementerade en if-sats som retunerar TournamentFull om det är antal spelare är mer eller lika med 16. |
| REFACTOR | – | la till en private const som förvarar max antal spelare för tunering istället för att definiera denna i if-sats. |


## KRAV-03 – Anmälan till turnering

| Steg | Test | Resultat |
|---|---|---|
| RED | – | Ej genomfört. Den befintliga implementationen uppfyllde redan kravet. |
| GREEN | RegisterPlayerAsync_WhenPlayerIsEligible_ReturnsSuccess | Passed: Testet blev grönt direkt eftersom den befintliga implementationen redan hanterade anmälan till turneringen korrekt. |
| REFACTOR | – | Inga ändringar behövdes. |



## KRAV-06 – Visa deltagare

| Steg | Test | Resultat |
|---|---|---|
| RED | – | Ej genomfört. Den befintliga implementationen uppfyllde redan kravet. |
| GREEN | GetPlayersAsync_WhenPlayersAreRegistered_ReturnsPlayers | Passed: Testet blev grönt direkt eftersom den befintliga implementationen redan hämtade alla registrerade spelare. |
| REFACTOR | – | Inga ändringar behövdes. |











