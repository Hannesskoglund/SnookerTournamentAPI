
using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;
using SnookerTournamentAPIHannes.Services;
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

        private readonly Mock<INotificationService> _notificationServiceMock = new();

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
            _sut = new TournamentService(_tournamentRepositoryMock.Object, _playerRepositoryMock.Object, _notificationServiceMock.Object);
        }


        private static List<Player> CreateTestPlayers(int count)
        {
            return Enumerable.Range(1, count)
                .Select(i => new Player
                {
                    Id = i,
                    FirstName = $"Player{i}",
                    LastName = $"Test{i}",
                    Email = $"player{i}@example.com"
                })
                .ToList();
        }

        [Fact]

        public async Task RegisterPlayerAsync_WhenTournamentDoesNotExist_ReturnsTournamentNotFound()
        {
            var tournamentId = 999;
            var playerId = 10;
            _tournamentRepositoryMock.Setup(r => r.GetByIdAsync(tournamentId)).ReturnsAsync((Tournament?)null);

            var result = await _sut.RegisterPlayerAsync(tournamentId, playerId);
            Assert.Equal(RegistrationResult.TournamentNotFound, result);

            _tournamentRepositoryMock.Verify(
                r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()),
                Times.Never);
        }


        [Fact]

        public async Task RegisterPlayerAsync_WhenPlayerDoesNotExist_ReturnsPlayerNotFound()
        {
            var tournamentId = 1;
            var playerId = 999;
            _tournamentRepositoryMock.Setup(r => r.GetByIdAsync(tournamentId)).ReturnsAsync(_tournament);

            _playerRepositoryMock.Setup(r => r.GetByIdAsync(playerId)).ReturnsAsync((Player?)null);

            var result = await _sut.RegisterPlayerAsync(tournamentId, playerId);
            Assert.Equal(RegistrationResult.PlayerNotFound, result);
            _tournamentRepositoryMock.Verify(
                r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()),
                Times.Never);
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


        [Theory]
        [InlineData(16)]
        [InlineData(17)]
        public async Task RegisterPlayerAsync_WhenTournamentIsFull_Returntournamentfull(int numberOfPlayers)
        {
            var tournamentId = 1;
            var playerid = 10;
            _tournamentRepositoryMock.Setup(r => r.GetByIdAsync(tournamentId)).ReturnsAsync(_tournament);
            _playerRepositoryMock.Setup(r => r.GetByIdAsync(playerid)).ReturnsAsync(_player);

            _tournamentRepositoryMock.Setup(r => r.IsPlayerRegisteredAsync(tournamentId, playerid)).ReturnsAsync(false);

            _tournamentRepositoryMock.Setup(r => r.GetRegistrationCountAsync(tournamentId)).ReturnsAsync(numberOfPlayers);

            var result = await _sut.RegisterPlayerAsync(tournamentId, playerid);

            Assert.Equal(RegistrationResult.TournamentFull, result);

            _tournamentRepositoryMock.Verify(
                r => r.AddRegistrationAsync(It.IsAny<TournamentRegistration>()),
                Times.Never);

        }



        [Theory]
        [InlineData(0)]
        [InlineData(15)]
        public async Task RegisterPlayerAsync_WhenRegistrationCountIsBelowMax_ReturnsSuccess(int numberOfPlayers)
        {
            var tournamentId = 1;
            var playerid = 10;
            _tournamentRepositoryMock.Setup(r => r.GetByIdAsync(tournamentId)).ReturnsAsync(_tournament);
            _playerRepositoryMock.Setup(r => r.GetByIdAsync(playerid)).ReturnsAsync(_player);

            _tournamentRepositoryMock.Setup(r => r.IsPlayerRegisteredAsync(tournamentId, playerid)).ReturnsAsync(false);

            _tournamentRepositoryMock.Setup(r => r.GetRegistrationCountAsync(tournamentId)).ReturnsAsync(numberOfPlayers);

            var result = await _sut.RegisterPlayerAsync(tournamentId, playerid);

            Assert.Equal(RegistrationResult.Success, result);

            _tournamentRepositoryMock.Verify(
                r => r.AddRegistrationAsync(It.Is<TournamentRegistration>(tr => tr.TournamentId == tournamentId && tr.PlayerId == playerid)),
                Times.Once);
        }


        [Fact]

        public async Task GetPlayersAsync_WhenPlayersAreRegistered_ReturnsPlayers()
        {
            var tournamentId = 1;
            var registeredPlayers = new List<Player>
            {
        new() { Id = 1, FirstName = "Ronnie", LastName = "O'Sullivan", Email = "ronnie@example.com" },
        new() { Id = 2, FirstName = "Judd", LastName = "Trump", Email = "judd@example.com" }
            };

            _tournamentRepositoryMock.Setup(r => r.GetPlayersAsync(tournamentId)).ReturnsAsync(registeredPlayers);

            var result = await _sut.GetPlayersAsync(tournamentId);

            Assert.Equal(registeredPlayers,result);

            _tournamentRepositoryMock.Verify(r => r.GetPlayersAsync(tournamentId), Times.Once);
        }

        [Fact]

        public async Task GetPlayersAsync_WhenNoPlayersAreRegistered_ReturnsEmptyList()
        {
            var tournamentId = 1;
            _tournamentRepositoryMock.Setup(r => r.GetPlayersAsync(tournamentId)).ReturnsAsync(new List<Player>());
            var result = await _sut.GetPlayersAsync(tournamentId);
            Assert.Empty(result);
            _tournamentRepositoryMock.Verify(r => r.GetPlayersAsync(tournamentId), Times.Once);
        }

        [Fact]
        public async Task DrawMatchesAsync_WhenTournamentDoesNotExist_ReturnsTournamentNotFound()
        {
            var tournamentId = 999;
            _tournamentRepositoryMock.Setup(r => r.GetByIdAsync(tournamentId)).ReturnsAsync((Tournament?)null);
            var result = await _sut.DrawMatchesAsync(tournamentId);

            Assert.Equal(DrawStatus.TournamentNotFound, result.Status);
            Assert.Empty(result.Matches);
            _tournamentRepositoryMock.Verify(r => r.AddMatchesAsync(It.IsAny<List<Models.Match>>()), Times.Never);
        }

        [Theory]
        [InlineData(0)]
        [InlineData(7)]
        public async Task DrawMatchesAsync_WhenFewerThan8Players_ReturnsTooFewPlayers(int playercount)
        {
            var tournamentId = 1;
            var players = CreateTestPlayers(playercount);
            _tournamentRepositoryMock.Setup(r => r.GetByIdAsync(tournamentId)).ReturnsAsync(_tournament);
            _tournamentRepositoryMock.Setup(r => r.GetPlayersAsync(tournamentId)).ReturnsAsync(players);

            var result = await _sut.DrawMatchesAsync(tournamentId);
            Assert.Equal(DrawStatus.TooFewPlayers, result.Status);
            Assert.Empty(result.Matches);
            _tournamentRepositoryMock.Verify(r => r.AddMatchesAsync(It.IsAny<List<Models.Match>>()), Times.Never);
        }

        [Theory]
        [InlineData(9)]
        [InlineData(15)]
        public async Task DrawMatchesAsync_WhenOddNumberOfPlayers_ReturnsOddNumberOfPlayers(int playercount)
        {
            var tournamentId = 1;
            var players = CreateTestPlayers(playercount);
            _tournamentRepositoryMock.Setup(r => r.GetByIdAsync(tournamentId)).ReturnsAsync(_tournament);
            _tournamentRepositoryMock.Setup(r => r.GetPlayersAsync(tournamentId)).ReturnsAsync(players);
            var result = await _sut.DrawMatchesAsync(tournamentId);
            Assert.Equal(DrawStatus.OddNumberOfPlayers, result.Status);
            Assert.Empty(result.Matches);
            _tournamentRepositoryMock.Verify(r => r.AddMatchesAsync(It.IsAny<List<Models.Match>>()), Times.Never);
        }


        [Theory]
        [InlineData(8)]
        [InlineData(10)]
        [InlineData(16)]

        public async Task DrawMatchesAsync_WithValidEvenPlayerCount_CreatesUniquePairsAndSavesMatches(int playercount)
        {
            var tournamentId = 1;
            var players = CreateTestPlayers(playercount);
            _tournamentRepositoryMock.Setup(r => r.GetByIdAsync(tournamentId)).ReturnsAsync(_tournament);
            _tournamentRepositoryMock.Setup(r => r.GetPlayersAsync(tournamentId)).ReturnsAsync(players);

            var result = await _sut.DrawMatchesAsync(tournamentId);
            
            Assert.Equal(DrawStatus.Success, result.Status);
            Assert.Equal(playercount / 2, result.Matches.Count);

            var pairedPlayerIds = result.Matches
         .SelectMany(m => new[] { m.Player1Id, m.Player2Id })
         .ToList();

            Assert.All(result.Matches, m =>
            {
                Assert.Equal(tournamentId, m.TournamentId);
                Assert.NotEqual(m.Player1Id, m.Player2Id);
            });

            Assert.Equal(playercount, pairedPlayerIds.Count);
            Assert.Equal(playercount, pairedPlayerIds.Distinct().Count());
            Assert.Equal(players.Select(p => p.Id).OrderBy(id => id), pairedPlayerIds.OrderBy(id => id));

            _tournamentRepositoryMock.Verify(
                r => r.AddMatchesAsync(It.Is<List<Models.Match>>(m => m.Count == playercount / 2)),
                Times.Once);
        }
        //VG
        [Fact] 
        public async Task RegisterPlayerAsync_WhenRegistrationSucceeds_SendsConfirmationOnce()
        {
            var tournamentId = 1;
            var playerId = 10;
            _tournamentRepositoryMock.Setup(r => r.GetByIdAsync(tournamentId)).ReturnsAsync(_tournament);
            _playerRepositoryMock.Setup(r => r.GetByIdAsync(playerId)).ReturnsAsync(_player);
            _tournamentRepositoryMock.Setup(r => r.IsPlayerRegisteredAsync(tournamentId, playerId)).ReturnsAsync(false);
            var result = await _sut.RegisterPlayerAsync(tournamentId, playerId);
            Assert.Equal(RegistrationResult.Success, result);
            _notificationServiceMock.Verify(
                n => n.SendRegistrationConfirmationAsync(It.Is<Player>(p => p.Id == playerId)),
                Times.Once);
        }

        [Theory]
        [InlineData(RegistrationResult.PlayerNotFound)]
        [InlineData(RegistrationResult.TournamentNotFound)]
        [InlineData(RegistrationResult.AlreadyRegistered)]
        [InlineData(RegistrationResult.TournamentFull)]

        public async Task RegisterPlayerAsync_WhenRegistrationFails_DoesNotSendConfirmation(RegistrationResult expectedResult)
        {
            var tournamentId = 1;
            var playerId = 10;
            _tournamentRepositoryMock.Setup(r => r.GetByIdAsync(tournamentId)).ReturnsAsync(_tournament);
            _playerRepositoryMock.Setup(r => r.GetByIdAsync(playerId)).ReturnsAsync(_player);
            _tournamentRepositoryMock.Setup(r => r.IsPlayerRegisteredAsync(tournamentId, playerId)).ReturnsAsync(false);
            _tournamentRepositoryMock.Setup(r => r.GetRegistrationCountAsync(tournamentId)).ReturnsAsync(0);

           switch (expectedResult)
            {
                case RegistrationResult.PlayerNotFound:
                    _playerRepositoryMock.Setup(r => r.GetByIdAsync(playerId)).ReturnsAsync((Player?)null);
                    break;
                case RegistrationResult.TournamentNotFound:
                    _tournamentRepositoryMock.Setup(r => r.GetByIdAsync(tournamentId)).ReturnsAsync((Tournament?)null);
                    break;
                case RegistrationResult.AlreadyRegistered:
                    _tournamentRepositoryMock.Setup(r => r.IsPlayerRegisteredAsync(tournamentId, playerId)).ReturnsAsync(true);
                    break;
                case RegistrationResult.TournamentFull:
                    _tournamentRepositoryMock.Setup(r => r.GetRegistrationCountAsync(tournamentId)).ReturnsAsync(16);
                    break;
            }
            var result = await _sut.RegisterPlayerAsync(tournamentId, playerId);
            Assert.Equal(expectedResult, result); 
            _notificationServiceMock.Verify(
                n => n.SendRegistrationConfirmationAsync(It.IsAny<Player>()),
                Times.Never);
        }



    }
}
