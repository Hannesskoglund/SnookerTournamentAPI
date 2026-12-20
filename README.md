# Snooker Tournament API

Startprojekt för den individuella examinationen i **Testdriven utveckling (TDD)** – Systemutvecklare .NET, Systementor AB.

Projektet är ett **ASP.NET Core Web API** för att hantera spelare, snookerturneringar och tävlingsanmälningar. Den individuella examinationen är genomförd: **KRAV-01–07 och VG01** är implementerade och verifierade med enhets- och integrationstester.

## Tekniker

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core med SQL Server
- Code First och migrations
- Dependency Injection (DI)
- Controllers, services och repositories
- Swagger för manuell API-testning
- xUnit, Moq och WebApplicationFactory för automatiserade tester
- SQLite InMemory för isolerade integrationstester

## Förutsättningar

- .NET 8 SDK och exempelvis Visual Studio
- En lokalt installerad och startad **SQL Server** som kan nås via `localhost`
- Behörighet att skapa databasen med Windows-autentisering

## Kom igång

1. Klona repositoryt:

   ```bash
   git clone https://github.com/robertjohansson-sys/SnookerTournamentAPI.git
   ```

2. Öppna `SnookerTournamentAPI.slnx` i Visual Studio.
3. Kontrollera anslutningssträngen i `SnookerTournamentAPI/appsettings.json`:

   ```text
   Server=localhost;Database=SnookerMatchDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=True
   ```

4. Starta **SnookerTournamentAPI** med utvecklingsprofilen `http` eller `https`.
5. Öppna Swagger. Med `http`-profilen är adressen normalt:

   **http://localhost:5233/swagger**

Vid uppstart använder `DataInitializer` Entity Framework Cores `MigrateAsync()` för att applicera befintliga migrations och skapa databasen om den saknas. Därefter läggs grunddata in om respektive tabell är tom. Det behövs därför normalt inte något manuellt `Update-Database` för det medföljande databasschemat.

**Obs:** SQL Server måste vara installerad, igång och tillgänglig. Om din instans inte heter `localhost` behöver anslutningssträngen anpassas.

### Körning från terminalen

Från repositoryts rot kan API:t även startas med:

```bash
dotnet run --project SnookerTournamentAPI/SnookerTournamentAPIHannes.csproj
```

Swagger finns därefter normalt på **http://localhost:5233/swagger** med `http`-profilen.

## Grunddata

Vid första uppstart skapas bland annat turneringen **Karlstad Snooker Open** och nio spelare, exempelvis Ronnie O'Sullivan, Judd Trump och Mark Selby. Spelarna är inte automatiskt anmälda till turneringen.

Grunddata är till för manuell kontroll i Swagger. Automatiserade tester ska skapa och isolera sin egen testdata.

## API-endpoints

| Metod | Endpoint | Beskrivning |
|---|---|---|
| GET | `/api/players` | Hämta alla spelare |
| GET | `/api/players/{id}` | Hämta spelare med ID |
| POST | `/api/players` | Registrera spelare |
| GET | `/api/tournaments` | Hämta turneringar |
| GET | `/api/tournaments/{id}` | Hämta turnering med ID |
| POST | `/api/tournaments/{id}/registrations` | Anmäl en spelare till turneringen |
| GET | `/api/tournaments/{id}/players` | Hämta turneringens deltagare |
| POST | `/api/tournaments/{id}/draw` | Lotta deltagare till matcher |

Vid anmälan tar `POST /api/tournaments/{id}/registrations` emot ett **heltal** (`playerId`) som JSON i request body, till exempel `1` – inte ett objekt som `{ "playerId": 1 }`.

## Status för examinationsuppgiften

Följ den separata **inlämningsuppgiften** för fullständig kravspecifikation, G/VG-kriterier och dokumentation.

Följande funktioner är implementerade och verifierade:

- **KRAV-01:** Registrera spelare med unik e-postadress. E-post normaliseras med `Trim()` och `ToLowerInvariant()`; dubblett ger `409 Conflict`.
- **KRAV-02:** Visa spelare via lista och ID. Saknat ID ger `404 Not Found`.
- **KRAV-03:** Anmäl en befintlig spelare till en befintlig turnering.
- **KRAV-04:** Förhindra att samma spelare anmäls två gånger till samma turnering (`409 Conflict`).
- **KRAV-05:** Begränsa antalet deltagare till 16 per turnering. Den 17:e anmälan avvisas med `409 Conflict`.
- **KRAV-06:** Visa turneringens registrerade deltagare.
- **KRAV-07:** Lotta matcher. Turnering måste finnas, ha minst 8 spelare och ett jämnt antal; ogiltiga fall ger `400 Bad Request` eller `404 Not Found`.
- **VG01:** Skicka notifiering vid lyckad registrering, men inte vid misslyckad registrering. Testas med mock och fake.

Studenten har även verifierat funktionaliteten med enhetstester och integrationstester samt dokumenterat testresultat enligt inlämningsuppgiften.

## Testning

Enhetstester kan isolera serviceberoenden genom att mocka repositoryinterfaces, exempelvis med **Moq**.

Integrationstester ska testa API:t genom HTTP-anrop och använda en **separat, isolerad testdatabas**. De får inte använda eller ändra `SnookerMatchDb`. I detta projekt används `WebApplicationFactory` med **SQLite InMemory** och `HttpClient`. Startprojektets automatiska databasinitiering hanteras i testmiljön: när miljön är `Testing` hoppas `DataInitializer.InitializeAsync` över.

Testerna finns i två projekt:

| Projekt | Innehåll |
|---|---|
| `tests/SnookerTournamentAPI.UnitTests` | Enhetstester av `PlayerService` och `TournamentService` med Moq |
| `tests/SnookerTournamentAPI.IntegrationTests` | HTTP-tester mot API:t med `WebApplicationFactory`, SQLite InMemory och `NotificationFake` för notifieringar |

Kör alla tester från repositoryts rot:

```bash
dotnet test SnookerTournamentAPI.slnx
```

Kör ett enskilt testprojekt:

```bash
dotnet test tests/SnookerTournamentAPI.UnitTests/SnookerTournamentAPI.UnitTests.csproj
dotnet test tests/SnookerTournamentAPI.IntegrationTests/SnookerTournamentAPI.IntegrationTests.csproj
```

Varje integrationstest skapar egen testdata med unika värden, bland annat GUID och unika e-postadresser. Testerna kan därför köras upprepade gånger utan att påverka varandra eller produktionsdatabasen.

## Dokumentation

Inlämningen kompletteras med följande dokument i `docs/`:

- `TestPlanHannes.pdf` – testplan (på engelska)
- `FelRapport Hannes.pdf` – felrapport med den kända avvikelsen
- `Acceptans bedömning.pdf` – acceptansbedömning per krav, sammanlagd bedömning och kort VG-testanalys
- `TestAnalys Hannes.pdf` – testanalys för KRAV-01–07 och VG01, inkl. mock/fake för notifiering

## Viktigt

Detta är ett **startprojekt** som nu är kompletterat enligt inlämningsuppgiften.

En känd avvikelse är dokumenterad i felrapporten: `POST /api/players` accepterar i dagsläget tomma strängar i `FirstName`, `LastName` och/eller `Email`. Avvikelsen är icke-blockerande för kravens huvudfunktionalitet, men bör åtgärdas genom indatavalidering.
