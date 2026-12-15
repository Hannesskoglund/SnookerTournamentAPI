using Moq;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPI.Services;
using SnookerTournamentAPIHannes.Services;

namespace SnookerTournamentAPI.UnitTests.Services
{
    public class PlayerServiceTests
    {
        private readonly Mock<IPlayerRepository> _playerRepositoryMock = new();

        private readonly PlayerService _sut;
        public PlayerServiceTests()
        {
            _sut = new PlayerService(_playerRepositoryMock.Object);
        }

        private static Player CreatePlayer(string email = "player@example.com") => new()
        {
            FirstName = "Test",
            LastName = "Testsson",
            Email = email
        };

        [Fact]

       public async Task GetAllAsync_WhenPlayersExist_ReturnsPlayers()
        {
            var players = new List<Player> { 
                
               CreatePlayer("test@example.com"),CreatePlayer("test2@example.com") };

            _playerRepositoryMock.Setup(r=>r.GetAllAsync()).ReturnsAsync(players);

            var result = await _sut.GetAllAsync();

            Assert.Equal(players, result);
            _playerRepositoryMock.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]

        public async Task GetByIdAsync_WhenPlayerExists_ReturnsPlayer()
        {
            var player = CreatePlayer();
            _playerRepositoryMock.Setup(r => r.GetByIdAsync(player.Id)).ReturnsAsync(player);

            var result = await _sut.GetByIdAsync(player.Id);
            Assert.Same(player, result);
            _playerRepositoryMock.Verify(r => r.GetByIdAsync(player.Id), Times.Once);
        }


        [Fact]
        public async Task GetByIdAsync_WhenPlayerDoesNotExist_ReturnsNull()
        {
            const int missingId = 999;
            _playerRepositoryMock.Setup(r => r.GetByIdAsync(missingId))
                       .ReturnsAsync((Player?)null);

            var result = await _sut.GetByIdAsync(missingId);

            Assert.Null(result);
        }

        [Fact]

        public async Task CreateAsync_WhenEmailIsUnique_ReturnsSuccessAndCreatesPlayer()
        {
            var player = CreatePlayer("test@example.com");
            _playerRepositoryMock.Setup(r => r.EmailExistsAsync(It.IsAny<string>()))
                       .ReturnsAsync(false);
            var result = await _sut.CreateAsync(player);

            Assert.Equal(PlayerCreationStatus.Success, result.Status);
            Assert.Same(player, result.Player);
            Assert.Equal("test@example.com", player.Email);
            _playerRepositoryMock.Verify(r => r.EmailExistsAsync(It.IsAny<string>()), Times.Once);
            _playerRepositoryMock.Verify(r => r.AddAsync(player), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_WhenEmailAlreadyExists_ReturnsEmailAlreadyExistsAndDoesNotCreate()
        {
            // Arrange
            var player = CreatePlayer("player@example.com");
            _playerRepositoryMock.Setup(r => r.EmailExistsAsync(It.IsAny<string>()))
                       .ReturnsAsync(true);

            // Act
            var result = await _sut.CreateAsync(player);

            // Assert
            Assert.Equal(PlayerCreationStatus.EmailAlreadyExists, result.Status);
            Assert.Null(result.Player);
            _playerRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Player>()), Times.Never);
        }

        [Fact]
        public async Task CreateAsync_WhenEmailDiffersOnlyByCase_IsTreatedAsDuplicate()
        {
            // Arrange
            var player = CreatePlayer("  Player@Example.com  ");
            _playerRepositoryMock.Setup(r => r.EmailExistsAsync("player@example.com"))
                       .ReturnsAsync(true);

            // Act
            var result = await _sut.CreateAsync(player);

            // Assert
            Assert.Equal(PlayerCreationStatus.EmailAlreadyExists, result.Status);
            _playerRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Player>()), Times.Never);
        }


    }
}
