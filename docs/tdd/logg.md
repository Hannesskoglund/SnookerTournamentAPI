# TDD-logg

## KRAV-04 – dubbelanmälan

| Steg | Test | Resultat |
|---|---|---|
| RED | RegisterPlayerAsync_WhenPlayerAlreadyRegistered_ReturnsAlreadyRegistered | Failed: Expected: AlreadyRegistered, Actual: Success |
| GREEN | samma test | Passed: Lade till en if-sats som kontrollerar om spelaren redan är registrerad och returnerar AlreadyRegistered om så är fallet. |
| REFACTOR | – | Inga ändringar behövdes. |

## KRAV-05 Maximalt 15 spelare

| Steg | Test | Resultat |
|---|---|---|
| RED | RegisterPlayerAsync_WhenTournamentIsFull_Returntournamentfull | Failed Expected: TournamentFull, Actual:   Success |
| GREEN | samma test | Passed: Lade till en variable för registrationcount och implementerade en if-sats som retunerar TournamentFull om det är antal spelare är mer eller lika med 16. |
| REFACTOR | – | la till en private const som förvarar max antal spelare för tunering istället för att definiera denna i if-sats. |








