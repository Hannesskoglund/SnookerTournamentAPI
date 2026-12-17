using SnookerTournamentAPI.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace SnookerTournamentAPI.IntegrationTests.ControllerTests
{
    public class TournamentControllerTests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly TestWebApplicationFactory _factory;

        public TournamentControllerTests(TestWebApplicationFactory factory)
        {
            _factory = factory;
            _factory.InitializeDatabase();
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task RegistrationFlow_CreatePlayer_Register_GetPlayers_ReturnsRegisteredPlayer()
        {
            var tournament = await _factory.CreateTournamentAsync();
            var player = new
            {
                FirstName = "Test",
                LastName = "Testsson",
                Email = $"player-{Guid.NewGuid()}@example.com"
            };

           var createPlayerResponse = await _client.PostAsJsonAsync("/api/players", player);
            Assert.Equal(HttpStatusCode.Created, createPlayerResponse.StatusCode);

            var createdPlayer = await createPlayerResponse.Content.ReadFromJsonAsync<Player>();
            Assert.NotNull(createdPlayer);

            var registerResponse = await _client.PostAsJsonAsync($"/api/tournaments/{tournament.Id}/registrations",createdPlayer!.Id);
            Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);

            var getPlayersResponse = await _client.GetAsync($"/api/tournaments/{tournament.Id}/players");
            Assert.Equal(HttpStatusCode.OK, getPlayersResponse.StatusCode);

            var players = await getPlayersResponse.Content.ReadFromJsonAsync<List<Player>>();

            Assert.NotNull(players);
            Assert.Contains(players!, p=> p.Id == createdPlayer.Id);
        }

        [Fact]

        public async Task PostRegistration_WhenPlayerAlreadyRegistered_Returns409()
        {
            var tournament = await _factory.CreateTournamentAsync();
            var player = new
            {
                FirstName = "Test",
                LastName = "Testsson",
                Email = $"player-{Guid.NewGuid()}@example.com"
            };
            var createPlayerResponse = await _client.PostAsJsonAsync("/api/players", player);
            Assert.Equal(HttpStatusCode.Created, createPlayerResponse.StatusCode);
            var createdPlayer = await createPlayerResponse.Content.ReadFromJsonAsync<Player>();
            Assert.NotNull(createdPlayer);
            var registerResponse1 = await _client.PostAsJsonAsync($"/api/tournaments/{tournament.Id}/registrations", createdPlayer!.Id);
            Assert.Equal(HttpStatusCode.OK, registerResponse1.StatusCode);
            var registerResponse2 = await _client.PostAsJsonAsync($"/api/tournaments/{tournament.Id}/registrations", createdPlayer!.Id);
            Assert.Equal(HttpStatusCode.Conflict, registerResponse2.StatusCode);
        }

        [Fact]
        public async Task PostRegistration_WhenTournamentIsFull_Returns409()
        {
            var tournament = await _factory.CreateTournamentAsync();
            for (int i = 0; i < 16; i++)
            {
                var player = new
                {
                    FirstName = $"Test{i}",
                    LastName = $"Testsson{i}",
                    Email = $"player-{Guid.NewGuid()}@example.com"
                };
                var createPlayerResponse = await _client.PostAsJsonAsync("/api/players", player);
                Assert.Equal(HttpStatusCode.Created, createPlayerResponse.StatusCode);
                var createdPlayer = await createPlayerResponse.Content.ReadFromJsonAsync<Player>();
                Assert.NotNull(createdPlayer);
                var registerResponse = await _client.PostAsJsonAsync($"/api/tournaments/{tournament.Id}/registrations", createdPlayer!.Id);
                Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
            }
            var extraPlayer = new
            {
                FirstName = "Extra",
                LastName = "Player",
                Email = $"extra-{Guid.NewGuid()}@example.com"
            };
            var createExtraPlayerResponse = await _client.PostAsJsonAsync("/api/players", extraPlayer);
            Assert.Equal(HttpStatusCode.Created, createExtraPlayerResponse.StatusCode);
            var createdExtraPlayer = await createExtraPlayerResponse.Content.ReadFromJsonAsync<Player>();
            Assert.NotNull(createdExtraPlayer);
            var registerExtraResponse = await _client.PostAsJsonAsync($"/api/tournaments/{tournament.Id}/registrations", createdExtraPlayer!.Id);
            Assert.Equal(HttpStatusCode.Conflict, registerExtraResponse.StatusCode);
        }

        [Fact]

        public async Task GetTournamentPlayers_WhenTournamentHasNoRegistrations_ReturnsEmptyList()
        {
            var tournament = await _factory.CreateTournamentAsync();
            var response = await _client.GetAsync($"/api/tournaments/{tournament.Id}/players");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var players = await response.Content.ReadFromJsonAsync<List<Player>>();
            Assert.NotNull(players);
            Assert.Empty(players);
        }

        [Fact]
        public async Task GetTournamentPlayers_AfterRegistrations_ReturnsRegisteredPlayers()
        {
            var tournament = await _factory.CreateTournamentAsync();
            var player1 = new
            {
                FirstName = "Test1",
                LastName = "Testsson1",
                Email = $"player1-{Guid.NewGuid()}@example.com"
            };
            var player2 = new
            {
                FirstName = "Test2",
                LastName = "Testsson2",
                Email = $"player2-{Guid.NewGuid()}@example.com"
            };

            var createPlayerResponse1 = await _client.PostAsJsonAsync("/api/players", player1);
            Assert.Equal(HttpStatusCode.Created, createPlayerResponse1.StatusCode); 
            var createdPlayer1 = await createPlayerResponse1.Content.ReadFromJsonAsync<Player>();
            Assert.NotNull(createdPlayer1);

            var createPlayerResponse2 = await _client.PostAsJsonAsync("/api/players", player2);
            Assert.Equal(HttpStatusCode.Created, createPlayerResponse2.StatusCode); 
            var createdPlayer2 = await createPlayerResponse2.Content.ReadFromJsonAsync<Player>();
            Assert.NotNull(createdPlayer2);

            var registerResponse1 = await _client.PostAsJsonAsync($"/api/tournaments/{tournament.Id}/registrations", createdPlayer1!.Id);
            Assert.Equal(HttpStatusCode.OK, registerResponse1.StatusCode); 

            var registerResponse2 = await _client.PostAsJsonAsync($"/api/tournaments/{tournament.Id}/registrations", createdPlayer2!.Id);
            Assert.Equal(HttpStatusCode.OK, registerResponse2.StatusCode); 

            var getPlayersResponse = await _client.GetAsync($"/api/tournaments/{tournament.Id}/players");
            Assert.Equal(HttpStatusCode.OK, getPlayersResponse.StatusCode);
            var players = await getPlayersResponse.Content.ReadFromJsonAsync<List<Player>>();
            Assert.NotNull(players);
            Assert.Contains(players!, p => p.Id == createdPlayer1.Id);
            Assert.Contains(players!, p => p.Id == createdPlayer2.Id);
        }

        [Fact]

        public async Task PostDraw_With8RegisteredPlayers_Returns200And4Matches()
        {
            var tournament = await _factory.CreateTournamentAsync();
            var registeredPlayersIds = new List<int>();
            for (int i = 0; i < 8; i++)
            {
                var player = new
                {
                    FirstName = $"Test{i}",
                    LastName = $"Testsson{i}",
                    Email = $"player-{Guid.NewGuid()}@example.com"
                };
                var createPlayerResponse = await _client.PostAsJsonAsync("/api/players", player);
                Assert.Equal(HttpStatusCode.Created, createPlayerResponse.StatusCode);
                var createdPlayer = await createPlayerResponse.Content.ReadFromJsonAsync<Player>();
                Assert.NotNull(createdPlayer);
                var registerResponse = await _client.PostAsJsonAsync($"/api/tournaments/{tournament.Id}/registrations", createdPlayer!.Id);
                Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
                registeredPlayersIds.Add(createdPlayer.Id);
            }
            var drawResponse = await _client.PostAsync($"/api/tournaments/{tournament.Id}/draw", null);
            Assert.Equal(HttpStatusCode.OK, drawResponse.StatusCode);
            var matches = await drawResponse.Content.ReadFromJsonAsync<List<Match>>();
            Assert.NotNull(matches);
            Assert.Equal(4, matches!.Count); // 8 players should result in 4 matches

            var allPlayerIdsInMatches = matches.SelectMany(m => new[] { m.Player1Id, m.Player2Id }).ToList();
            Assert.Equal(8, allPlayerIdsInMatches.Count);
            Assert.Equal(8,allPlayerIdsInMatches.Distinct().Count());
            Assert.All(matches, m => Assert.NotEqual(m.Player1Id, m.Player2Id));
            Assert.All(matches, m => Assert.Equal(tournament.Id, m.TournamentId));
            Assert.Equal(registeredPlayersIds.OrderBy(id => id), allPlayerIdsInMatches.OrderBy(id => id));
        }

        [Fact]
        public async Task PostDraw_With7RegisteredPlayers_Returns400()
        {
            var tournament = await _factory.CreateTournamentAsync();
            for (int i = 0; i < 7; i++)
            {
                var player = new
                {
                    FirstName = $"Test{i}",
                    LastName = $"Testsson{i}",
                    Email = $"player-{Guid.NewGuid()}@example.com"
                };
                var createPlayerResponse = await _client.PostAsJsonAsync("/api/players", player);
                Assert.Equal(HttpStatusCode.Created, createPlayerResponse.StatusCode);
                var createdPlayer = await createPlayerResponse.Content.ReadFromJsonAsync<Player>();
                Assert.NotNull(createdPlayer);
                var registerResponse = await _client.PostAsJsonAsync($"/api/tournaments/{tournament.Id}/registrations", createdPlayer!.Id);
                Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
            }
            var drawResponse = await _client.PostAsync($"/api/tournaments/{tournament.Id}/draw", null);
            Assert.Equal(HttpStatusCode.BadRequest, drawResponse.StatusCode);
        }

        [Fact]

        public async Task PostDraw_WithOddNumberOfPlayers_Returns400()
        {
            var tournament = await _factory.CreateTournamentAsync();
            for (int i = 0; i < 9; i++)
            {
                var player = new
                {
                    FirstName = $"Test{i}",
                    LastName = $"Testsson{i}",
                    Email = $"player-{Guid.NewGuid()}@example.com"
                };
                var createPlayerResponse = await _client.PostAsJsonAsync("/api/players", player);
                Assert.Equal(HttpStatusCode.Created, createPlayerResponse.StatusCode);
                var createdPlayer = await createPlayerResponse.Content.ReadFromJsonAsync<Player>();
                Assert.NotNull(createdPlayer);
                var registerResponse = await _client.PostAsJsonAsync($"/api/tournaments/{tournament.Id}/registrations", createdPlayer!.Id);
                Assert.Equal(HttpStatusCode.OK, registerResponse.StatusCode);
            }
            var drawResponse = await _client.PostAsync($"/api/tournaments/{tournament.Id}/draw", null);
            Assert.Equal(HttpStatusCode.BadRequest, drawResponse.StatusCode);
        }

        [Fact]
        public async Task PostDraw_WhenTournamentDoesNotExist_Returns404()
        {
            var drawResponse = await _client.PostAsync($"/api/tournaments/999/draw", null);
            Assert.Equal(HttpStatusCode.NotFound, drawResponse.StatusCode);
        }


    }

    
}
