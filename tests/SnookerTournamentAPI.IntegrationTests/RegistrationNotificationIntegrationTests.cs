using Microsoft.AspNetCore.Mvc.Testing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http.Json;
using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.IntegrationTests
{
    public class RegistrationNotificationIntegrationTests : IClassFixture<TestWebApplicationFactory>
    {
        private readonly HttpClient _client;
        private readonly TestWebApplicationFactory _factory;

        public RegistrationNotificationIntegrationTests(TestWebApplicationFactory factory)
        {
            _factory = factory;
            _factory.InitializeDatabase();
            _factory._notificationFake.ResetNotifications();
            _client = factory.CreateClient();
        }

        [Fact]
        public async Task PostRegistration_WhenSuccessful_TriggersNotificationOnce()
        {
            // Arrange
            var tournament = await _factory.CreateTournamentAsync();
            var player = new
            {
                FirstName = "Test",
                LastName = "Testsson",
                Email = $"player-{Guid.NewGuid()}@example.com"
            };
            var playerResponse = await _client.PostAsJsonAsync("/api/players", player);
            var createdPlayer = await playerResponse.Content.ReadFromJsonAsync<Player>();
            // Act
            var registrationResponse = await _client.PostAsJsonAsync(
    $"/api/tournaments/{tournament.Id}/registrations",
    createdPlayer!.Id);
            // Assert
            Assert.Equal(HttpStatusCode.OK, registrationResponse.StatusCode);
            Assert.Single(_factory._notificationFake.Notifications);
            Assert.Equal(createdPlayer.Id, _factory._notificationFake.Notifications.First().Id);
        }

        [Fact]
        public async Task PostRegistration_WhenRegistrationFails_DoesNotTriggerNotification()
        {
            // Arrange
            var tournament = await _factory.CreateTournamentAsync();
            var player = new
            {
                FirstName = "Test",
                LastName = "Testsson",
                Email = $"player-{Guid.NewGuid()}@example.com"
            };
            var playerResponse = await _client.PostAsJsonAsync("/api/players", player);
            var createdPlayer = await playerResponse.Content.ReadFromJsonAsync<Player>();
            // Act
            // Attempt to register the same player twice to trigger a failure
            // Act
            await _client.PostAsJsonAsync($"/api/tournaments/{tournament.Id}/registrations", createdPlayer!.Id);
            var secondRegistrationResponse = await _client.PostAsJsonAsync(
                $"/api/tournaments/{tournament.Id}/registrations",
                createdPlayer!.Id);
            // Assert
            Assert.Equal(HttpStatusCode.Conflict, secondRegistrationResponse.StatusCode);
            Assert.Single(_factory._notificationFake.Notifications); // Only the first successful registration should trigger a notification
        }


    }
}
