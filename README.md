# Snooker Tournament API

Startprojekt för den individuella examinationen i **Testdriven utveckling (TDD)** – Systemutvecklare .NET, Systementor AB.

Projektet är ett **ASP.NET Core Web API** för att hantera spelare, snookerturneringar och tävlingsanmälningar. En del funktionalitet är redan implementerad. Andra affärsregler är avsiktligt ofärdiga och ska utvecklas och testas utifrån den separata inlämningsuppgiften.

## Tekniker

- .NET 8 / ASP.NET Core Web API
- Entity Framework Core med SQL Server
- Code First och migrations
- Dependency Injection (DI)
- Controllers, services och repositories
- Swagger för manuell API-testning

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
| POST | `/api/tournaments/{id}/draw` | Lotta deltagare till matcher (**inte implementerad än**) |

Vid anmälan tar `POST /api/tournaments/{id}/registrations` emot ett **heltal** (`playerId`) som JSON i request body, till exempel `1` – inte ett objekt som `{ "playerId": 1 }`.

## Vad återstår i examinationsuppgiften?

Följ den separata **inlämningsuppgiften** för fullständig kravspecifikation, G/VG-kriterier och dokumentation.

Startprojektet innehåller medvetet ofärdiga funktioner:

- **KRAV-01:** Förhindra registrering av spelare med samma e-postadress.
- **KRAV-04:** Förhindra att en spelare anmäls två gånger till samma turnering.
- **KRAV-05:** Begränsa antalet deltagare till 16 per turnering.
- **KRAV-07:** Implementera lottning och hantering av otillåtna lottningar.

Studenterna ska även verifiera befintlig funktionalitet, skriva enhetstester och integrationstester samt dokumentera testresultat enligt inlämningsuppgiften.

## Testning

Enhetstester kan isolera serviceberoenden genom att mocka repositoryinterfaces, exempelvis med **Moq**.

Integrationstester ska testa API:t genom HTTP-anrop och använda en **separat, isolerad testdatabas**. De får inte använda eller ändra `SnookerMatchDb`. En möjlig lösning är `WebApplicationFactory` med SQLite InMemory eller en separat SQL Server-testdatabas. Startprojektets automatiska databasinitiering behöver hanteras korrekt i testmiljön.

Eventuella testprojekt skapas som en del av examinationen. Följ uppgiftens instruktioner och bedömningskriterier.

## Viktigt

Detta är ett **startprojekt**, inte en färdig lösning. Vissa endpoints kan returnera fel eller tillåta beteenden som strider mot kravspecifikationen. Det är avsiktligt och ska åtgärdas genom testdriven utveckling.
