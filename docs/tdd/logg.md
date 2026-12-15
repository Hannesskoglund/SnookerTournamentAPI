# TDD-logg

# UnitTests
## KRAV-01 – Registrera spelare / unik e-postadress

| Steg | Test | Resultat |
|---|---|---|
| RED | CreateAsync_WhenEmailIsUnique_ReturnsSuccessAndCreatesPlayer | Failed: Expected: EmailExistsAsync anropad 1 gång, Actual: 0 gånger (Moq.MockException). |
| RED | CreateAsync_WhenEmailAlreadyExists_ReturnsEmailAlreadyExistsAndDoesNotCreate | Failed: Expected: EmailAlreadyExists, Actual: Success. AddAsync anropades trots förväntan Never. |
| RED | CreateAsync_WhenEmailDiffersOnlyByCase_IsTreatedAsDuplicate | Failed: Expected: EmailAlreadyExists, Actual: Success. AddAsync anropades trots förväntan Never. |
| GREEN | samma tre tester | Ej genomfört ännu: återställ EmailExistsAsync-kontrollen i PlayerService.CreateAsync så returneras EmailAlreadyExists och AddAsync hoppas över. |
| REFACTOR | – | Ej genomfört ännu: normalisera e-post med Trim + ToLowerInvariant och städa oanvända usingar i PlayersController. |

## KRAV-02 – Visa spelare

| Steg | Test | Resultat |
|---|---|---|
| RED | – | Ej genomfört. GetAllAsync och GetByIdAsync fungerade redan. |
| GREEN | GetAllAsync_WhenPlayersExist_ReturnsPlayers, GetByIdAsync_WhenPlayerExists_ReturnsPlayer, GetByIdAsync_WhenPlayerDoesNotExist_ReturnsNull | Passed: Befintlig implementation returnerade spelarna och null när spelaren saknades. |
| REFACTOR | – | Inga ändringar behövdes. |

## KRAV-03 – Anmälan till turnering

| Steg | Test | Resultat |
|---|---|---|
| RED | – | Ej genomfört. Den befintliga implementationen uppfyllde redan kravet. |
| GREEN | RegisterPlayerAsync_WhenPlayerIsEligible_ReturnsSuccess | Passed: Testet blev grönt direkt eftersom den befintliga implementationen redan hanterade anmälan till turneringen korrekt. |
| REFACTOR | – | Inga ändringar behövdes. |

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



## KRAV-06 – Visa deltagare

| Steg | Test | Resultat |
|---|---|---|
| RED | – | Ej genomfört. Den befintliga implementationen uppfyllde redan kravet. |
| GREEN | GetPlayersAsync_WhenPlayersAreRegistered_ReturnsPlayers | Passed: Testet blev grönt direkt eftersom den befintliga implementationen redan hämtade alla registrerade spelare. |
| REFACTOR | – | Inga ändringar behövdes. |



## KRAV-07 – Lottning (POST /api/tournaments/{id}/draw)

| Steg | Test | Resultat |
|---|---|---|
| RED | DrawMatchesAsync_WhenTournamentDoesNotExist_ReturnsTournamentNotFound` | Failed: System.NotImplementedException: The method or operation is not implemented. (från CreateDraw) |
| RED | DrawMatchesAsync_WhenFewerThan8Players_ReturnsTooFewPlayers [0, 7] | Failed: System.NotImplementedException |
| RED | DrawMatchesAsync_WhenOddNumberOfPlayers_ReturnsOddNumberOfPlayers [9, 15] | Failed: System.NotImplementedException |
| RED | DrawMatchesAsync_WithValidEvenPlayerCount_CreatesUniquePairsAndSavesMatches [8, 10, 16] | Failed: System.NotImplementedException |
| GREEN | Samma 6 testfall | Passed |
| REFACTOR | Samma 6 testfall | Passed – extraherade MinPlayersForDraw = 8 |










