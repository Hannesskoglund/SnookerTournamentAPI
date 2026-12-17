using Microsoft.AspNetCore.Http.HttpResults;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SnookerTournamentAPI.IntegrationTests.ControllerTests
{
    public class PlayerControllerTests: IClassFixture<TestWebApplicationFactory>
    {
        private readonly HttpClient _client;

        private readonly TestWebApplicationFactory _factory;

        public PlayerControllerTests(TestWebApplicationFactory factory)
        {
            _factory = factory;
            _factory.InitializeDatabase();
            _client = factory.CreateClient();
        }
       


        [Fact]
        public async Task PostPlayer_WithValidData_Returns201AndCreatedPlayer()
        {
            var player = new
            {
                FirstName = "Test",
                LastName = "Testsson",
                Email = $"player-{Guid.NewGuid()}@example.com"
            };

            var response = await _client.PostAsJsonAsync("/api/players", player);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var createdPlayer = await response.Content.ReadFromJsonAsync<Player>();
            Assert.NotNull(createdPlayer);
            Assert.True(createdPlayer!.Id > 0);
            Assert.Equal(player.Email, createdPlayer.Email);


        }

        [Fact]
        public async Task PostPlayer_WithDuplicateEmail_Returns409Conflict()
        {
            var player = new
            {
                FirstName = "Test",
                LastName = "Testsson",
                Email = $"duplicate-{Guid.NewGuid()}@example.com"
            };
            var firstResponse = await _client.PostAsJsonAsync("/api/players", player);
            var secondResponse = await _client.PostAsJsonAsync("/api/players", player);

            Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);
            Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);
        }

        [Fact]
        public async Task GetPlayers_AfterCreatingPlayers_ReturnsCreatedPlayers()
        {
            var email1 = $"list1-{Guid.NewGuid()}@example.com";
            var email2 = $"list2-{Guid.NewGuid()}@example.com";

            await _client.PostAsJsonAsync("/api/players", new { FirstName = "A", LastName = "One", Email = email1 });
            await _client.PostAsJsonAsync("/api/players", new { FirstName = "B", LastName = "Two", Email = email2 });

            var response = await _client.GetAsync("/api/players");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var players = await response.Content.ReadFromJsonAsync<List<Player>>();
            Assert.NotNull(players);
            Assert.Contains(players!, p => p.Email == email1);
            Assert.Contains(players!, p => p.Email == email2);
        }

        [Fact]
        public async Task GetPlayerById_WhenPlayerExists_Returns200()
        {
     
            var player = new
            {
                FirstName = "Test",
                LastName = "Testsson",
                Email = $"player-{Guid.NewGuid()}@example.com"
            };

            var postResponse = await _client.PostAsJsonAsync("/api/players", player);
            Assert.Equal(HttpStatusCode.Created, postResponse.StatusCode);

            var createdPlayer = await postResponse.Content.ReadFromJsonAsync<Player>();
            Assert.NotNull(createdPlayer);

            var getResponse = await _client.GetAsync($"/api/players/{createdPlayer!.Id}");

            Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

            var fetchedPlayer = await getResponse.Content.ReadFromJsonAsync<Player>();
            Assert.NotNull(fetchedPlayer);
            Assert.Equal(createdPlayer.Id, fetchedPlayer!.Id);
            Assert.Equal(player.FirstName, fetchedPlayer.FirstName);
            Assert.Equal(player.LastName, fetchedPlayer.LastName);
            Assert.Equal(player.Email, fetchedPlayer.Email);
        }

        [Fact]
        public async Task GetPlayerById_WhenPlayerDoesNotExist_Returns404()
        {
            var response = await _client.GetAsync("/api/players/9999");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
