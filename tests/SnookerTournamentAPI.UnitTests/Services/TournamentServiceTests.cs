
using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnookerTournamentAPI.UnitTests.Services
{
    public class TournamentServiceTests
    {
        private readonly Mock<ITournamentRepository> _tournamentRepositoryMock = new();
        private readonly Mock<IPlayerRepository> _playerRepositoryMock = new();

        private readonly Tournament _tournament = new()
        {
            Id = 1,
            Name = "Tournament Test"
        };

        private readonly Player _player = new()
        {
            Id = 10,
            FirstName = "Test",
            LastName = "Testsson",
            Email = "test.testsson@example.com"
        };

        private readonly TournamentService _sut;

        public TournamentServiceTests()
        {
            _sut = new TournamentService(_tournamentRepositoryMock.Object, _playerRepositoryMock.Object);
        }

        [Fact]
        public async Task RegisterPlayerAsync_WithValidPlayer_returnSuccessAndaddedPlayer()
        {
            var tournamentId = 1;
            var playerId = 10;

            _tournamentRepositoryMock.Setup(r => r.GetByIdAsync(tournamentId)).ReturnsAsync(_tournament);

            _playerRepositoryMock.Setup(r => r.GetByIdAsync(playerId)).ReturnsAsync(_player);

            _tournamentRepositoryMock.Setup(r => r.IsPlayerRegisteredAsync(tournamentId, playerId)).ReturnsAsync(false);

            var result = await _sut.RegisterPlayerAsync(tournamentId, playerId);

            Assert.Equal(RegistrationResult.Success, result);
            _tournamentRepositoryMock.Verify(
                r => r.AddRegistrationAsync(It.Is<TournamentRegistration>(reg =>
                    reg.TournamentId == tournamentId &&
                    reg.PlayerId == playerId)),
                Times.Once);
        }

        [Fact]
        public async Task RegisterPlayerAsync_WhenPlayerAlreadyRegistered_ReturnsAlreadyRegistered()
        {
            var tournamentId = 1;
            var playerId = 10;

            _tournamentRepositoryMock.Setup(r => r.GetByIdAsync(tournamentId)).ReturnsAsync(_tournament);

            _playerRepositoryMock.Setup(r => r.GetByIdAsync(playerId)).ReturnsAsync(_player);

            _tournamentRepositoryMock
                .Setup(r => r.IsPlayerRegisteredAsync(tournamentId, playerId))
                .ReturnsAsync(true);

            var result = await _sut.RegisterPlayerAsync(tournamentId, playerId);

            Assert.Equal(RegistrationResult.AlreadyRegistered, result);
            _tournamentRepositoryMock.Verify(
                r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()),
                Times.Never);
        }
    }
}
