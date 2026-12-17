# TDD-logg

# UnitTests
## KRAV-01 – Registrera spelare / unik e-postadress

| Steg | Test | Resultat |
|---|---|---|
| RED | CreateAsync_WhenEmailIsUnique_ReturnsSuccessAndCreatesPlayer | Failed: Expected: EmailExistsAsync anropad 1 gång, Actual: 0 gånger (Moq.MockException). |
| RED | CreateAsync_WhenEmailAlreadyExists_ReturnsEmailAlreadyExistsAndDoesNotCreate | Failed: Expected: EmailAlreadyExists, Actual: Success. AddAsync anropades trots förväntan Never. |
| RED | CreateAsync_WhenEmailDiffersOnlyByCase_IsTreatedAsDuplicate | Failed: Expected: EmailAlreadyExists, Actual: Success. AddAsync anropades trots förväntan Never. |
| GREEN | samma tre tester | Passed: Lade till en if-sats som kontrollerar EmailExistsAsync och returnerar EmailAlreadyExists utan att anropa AddAsync. |
| REFACTOR | – | Passed: Normaliserade e-postadressen med Trim + ToLowerInvariant och behöll PlayerCreationResult.Ok()/Fail(). |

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
| RED | DrawMatchesAsync_WhenTournamentDoesNotExist_ReturnsTournamentNotFound | Failed: System.NotImplementedException: The method or operation is not implemented. (från CreateDraw) |
| RED | DrawMatchesAsync_WhenFewerThan8Players_ReturnsTooFewPlayers [0, 7] | Failed: System.NotImplementedException |
| RED | DrawMatchesAsync_WhenOddNumberOfPlayers_ReturnsOddNumberOfPlayers [9, 15] | Failed: System.NotImplementedException |
| RED | DrawMatchesAsync_WithValidEvenPlayerCount_CreatesUniquePairsAndSavesMatches [8, 10, 16] | Failed: System.NotImplementedException |
| GREEN | Samma 8 testfall | Passed |
| REFACTOR | Samma 8 testfall | Passed – extraherade MinPlayersForDraw = 8 |



# IntegrationTests

## KRAV-01 – Registrera spelare / unik e-postadress (POST /api/players)

| Steg | Test | Resultat |
|---|---|---|
| RED | PostPlayer_WithValidData_Returns201AndCreatedPlayer | Failed: Första försöket använde fel endpoint (/api/player i stället för /api/players) och gav därför inte 201 Created. |
| GREEN | samma test | Passed: Ändrade endpointen till /api/players och skickade giltig spelardata med unik e-post. Testet verifierar 201 Created, att spelaren returneras, att Id > 0 och att e-postadressen matchar. |
| RED | PostPlayer_WithDuplicateEmail_Returns409Conflict | Failed: Första POST-anropet gav 409 Conflict i stället för 201 Created eftersom samma hårdkodade e-postadress redan fanns i den delade in-memory-databasen. |
| GREEN | samma test | Passed: Skapade unik e-postadress per test med Guid.NewGuid(). Första anropet returnerade 201 Created och andra anropet med samma e-post returnerade 409 Conflict. |
| REFACTOR | Samma två tester | Passed: Använde PostAsJsonAsync, unika testdata per test och isolerad SQLite in-memory-databas via WebApplicationFactory. Testarna använder inte SnookerMatchDb. |

## KRAV-02 – Visa spelare (GET /api/players, GET /api/players/{id})

| Steg | Test | Resultat |
|---|---|---|
| RED | GetPlayers_AfterCreatingPlayers_ReturnsCreatedPlayers | Failed: Första versionen skapade bara en lokal lista och POST:ade inte spelarna. Testet kontrollerade endast att anropet lyckades och bevisade därför inte att de skapade spelarna returnerades. |
| GREEN | samma test | Passed: POST:ade två spelare med unika e-postadresser, anropade GET /api/players och verifierade 200 OK samt att båda spelarnas e-postadresser finns i svaret. |
| RED | – | Ej genomfört för get-by-id-testerna. Endpointen och implementationen fanns redan. |
| GREEN | GetPlayerById_WhenPlayerExists_Returns200 | Passed: Skapade en spelare via POST /api/players, hämtade spelaren med GET /api/players/{id} och verifierade 200 OK samt att Id, FirstName, LastName och Email matchar. |
| GREEN | GetPlayerById_WhenPlayerDoesNotExist_Returns404 | Passed: Anropade GET /api/players/9999 och verifierade 404 NotFound. |
| REFACTOR | Samma tre tester | Passed: Använde unik e-post med Guid.NewGuid() och tydligare assertions på response body i stället för enbart statuskod. |

## KRAV-03 – Anmälan till turnering (POST /api/tournaments/{id}/registrations)

| Steg | Test | Resultat |
|---|---|---|
| RED | – | Ej genomfört. Controller- och serviceimplementationen för registrering fanns redan. |
| GREEN | RegistrationFlow_CreatePlayer_Register_GetPlayers_ReturnsRegisteredPlayer | Passed: Skapade turnering via testhjälpmetoden CreateTournamentAsync(), skapade spelare via POST /api/players (201 Created), registrerade spelaren via POST /api/tournaments/{id}/registrations med playerId som JSON-body (200 OK) och verifierade att spelaren finns i GET /api/tournaments/{id}/players. |
| REFACTOR | – | Lade till CreateTournamentAsync() i TestWebApplicationFactory eftersom det inte finns något POST-endpoint för turneringar. |

## KRAV-04 – Dubbelanmälan (POST /api/tournaments/{id}/registrations)

| Steg | Test | Resultat |
|---|---|---|
| RED | – | Ej genomfört. Den befintliga implementationen och controller-mappningen för dubbelanmälan fanns redan. |
| GREEN | PostRegistration_WhenPlayerAlreadyRegistered_Returns409 | Passed: Skapade turnering och spelare, registrerade samma spelare två gånger och verifierade att första anropet gav 200 OK och andra anropet gav 409 Conflict. |
| REFACTOR | – | Inga ändringar behövdes. |

## KRAV-05 – Maximalt 16 spelare (POST /api/tournaments/{id}/registrations)

| Steg | Test | Resultat |
|---|---|---|
| RED | – | Ej genomfört. Den befintliga implementationen och controller-mappningen för full turnering fanns redan. |
| GREEN | PostRegistration_WhenTournamentIsFull_Returns409 | Passed: Skapade turnering och registrerade 16 spelare med unika e-postadresser (200 OK för varje). Försökte registrera en 17:e spelare och verifierade 409 Conflict. |
| REFACTOR | – | Inga ändringar behövdes. |

## KRAV-06 – Visa deltagare (GET /api/tournaments/{id}/players)

| Steg | Test | Resultat |
|---|---|---|
| RED | – | Ej genomfört. Den befintliga implementationen för att hämta deltagare fanns redan. |
| GREEN | GetTournamentPlayers_WhenTournamentHasNoRegistrations_ReturnsEmptyList | Passed: Skapade en turnering utan registrerade spelare, anropade GET /api/tournaments/{id}/players och verifierade 200 OK samt en tom lista. |
| GREEN | GetTournamentPlayers_AfterRegistrations_ReturnsRegisteredPlayers | Passed: Skapade turnering och två spelare, registrerade båda och verifierade 200 OK samt att båda spelarnas Id finns i deltagarlistan. |
| REFACTOR | samma tester | Passed: Lade till statuskontroller för create/register i setup-steget för att ge tydligare fel om förberedelserna misslyckas. |

## KRAV-07 – Lottning (POST /api/tournaments/{id}/draw)

| Steg | Test | Resultat |
|---|---|---|
| RED | – | Ej genomfört som klassisk RED mot implementationen. Draw-logiken och controller-mappningen fanns redan när integrationstesterna skrevs. |
| GREEN | PostDraw_With8RegisteredPlayers_Returns200And4Matches | Passed: Skapade turnering och registrerade 8 spelare med unika e-postadresser. Anropade POST /api/tournaments/{id}/draw, verifierade 200 OK och att 4 matcher returneras. |
| GREEN | samma test | Passed: Förstärkte testet med KRAV-07-invarianter: 8 spelar-ID:n i matcherna, alla ID:n unika, inga spelare mot sig själva, rätt TournamentId och samma spelare som registrerades. |
| RED | PostDraw_WithOddNumberOfPlayers_Returns400 | Failed: Första versionen använde 5 spelare, vilket gav 400 BadRequest på grund av “för få spelare”, inte på grund av udda antal. |
| GREEN | samma test | Passed: Ändrade antalet registrerade spelare till 9, så att 400 BadRequest verkligen beror på udda antal spelare. |
| GREEN | PostDraw_With7RegisteredPlayers_Returns400 | Passed: Skapade turnering med 7 registrerade spelare och verifierade 400 BadRequest. |
| GREEN | PostDraw_WhenTournamentDoesNotExist_Returns404 | Passed: Anropade POST /api/tournaments/999/draw och verifierade 404 NotFound. |
| REFACTOR | Samma draw-tester | Passed: Använde unika testdata per test, egna turneringar via CreateTournamentAsync() och tydliga assertions på statuskoder och matchinvariants. |




## KRAV-VG01 – Notifiering vid lyckad anmälan (enhetstester)

| Steg | Test | Resultat |
|---|---|---|
| RED | RegisterPlayerAsync_WhenRegistrationSucceeds_SendsConfirmationOnce | Failed: Expected: SendRegistrationConfirmationAsync anropad 1 gång, Actual: 0 gånger. TournamentService anropade inte notifieringstjänsten vid lyckad registrering. |
| GREEN | samma test | Passed: Lade till anrop till _notificationService.SendRegistrationConfirmationAsync(player) efter att registreringen sparats vid Success. |
| RED | – | Ej genomfört. Testet blev grönt direkt eftersom ingen notifiering anropades i något av felutfallen. |
| GREEN | RegisterPlayerAsync_WhenRegistrationFails_DoesNotSendConfirmation [PlayerNotFound, TournamentNotFound, AlreadyRegistered, TournamentFull] | Passed: Verifierade att notifieringen aldrig skickas (Times.Never) när registreringen misslyckas. |
| REFACTOR | samma tester | Passed: Lade till Mock<INotificationService> i TournamentServiceTests, uppdaterade konstruktorn för TournamentService med INotificationService och registrerade INotificationService/NotificationService i DI. |

