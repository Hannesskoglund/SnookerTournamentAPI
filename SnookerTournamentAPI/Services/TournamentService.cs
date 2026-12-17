using Microsoft.EntityFrameworkCore;
using SnookerTournamentAPI.Data;
using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPIHannes.Services;

namespace SnookerTournamentAPI.Services
{
    public class TournamentService : ITournamentService
    {
        private const int MaxPlayersPerTournament = 16;
        private const int MinPlayersForDraw = 8;
        private readonly ITournamentRepository _tournamentRepository;
        private readonly IPlayerRepository _playerRepository;

        private readonly INotificationService _notificationService;

        public TournamentService(ITournamentRepository tournamentRepository,
        IPlayerRepository playerRepository, INotificationService notificationService)
        {
            _tournamentRepository = tournamentRepository;
            _playerRepository = playerRepository;
            _notificationService = notificationService;
        }

        public async Task<List<Tournament>> GetAllAsync()
        {
            return await _tournamentRepository.GetAllAsync();
        }

        public async Task<Tournament?> GetByIdAsync(int id)
        {
            return await _tournamentRepository.GetByIdAsync(id);
        }

        public async Task<RegistrationResult> RegisterPlayerAsync(
            int tournamentId, int playerId)
        {
            var tournament =
                await _tournamentRepository.GetByIdAsync(tournamentId);

            if (tournament is null)
                return RegistrationResult.TournamentNotFound;

            var player =
                await _playerRepository.GetByIdAsync(playerId);

            if (player is null)
                return RegistrationResult.PlayerNotFound;

          

            if (await _tournamentRepository.IsPlayerRegisteredAsync(tournamentId, playerId))
            {
                return RegistrationResult.AlreadyRegistered;
            }

         


            var registrationCount= await _tournamentRepository.GetRegistrationCountAsync(tournamentId);
            if (registrationCount >= MaxPlayersPerTournament)
            {
                return RegistrationResult.TournamentFull;
            }

            var registration = new TournamentRegistration
            {
                TournamentId = tournamentId,
                PlayerId = playerId
            };

            await _tournamentRepository.AddRegistrationAsync(registration);

            await _notificationService.SendRegistrationConfirmationAsync(player);

            return RegistrationResult.Success;
        }

        public async Task<List<Player>> GetPlayersAsync(int tournamentId)
        {
            return await _tournamentRepository.GetPlayersAsync(tournamentId);
        }

        public async Task<DrawResult> DrawMatchesAsync(int tournamentId)
        {
            var tournament = await _tournamentRepository.GetByIdAsync(tournamentId);
            if (tournament is null)
                return new DrawResult { Status = DrawStatus.TournamentNotFound };

            var players = await _tournamentRepository.GetPlayersAsync(tournamentId);

            if (players.Count < MinPlayersForDraw)
                return new DrawResult { Status = DrawStatus.TooFewPlayers };

            if (players.Count % 2 != 0)
                return new DrawResult { Status = DrawStatus.OddNumberOfPlayers };

            var matches = CreateDraw(tournamentId, players);

            await _tournamentRepository.AddMatchesAsync(matches);

            return new DrawResult
            {
                Status = DrawStatus.Success,
                Matches = matches
            };
        }

        private List<Match> CreateDraw(int tournamentId, List<Player> players)
        {
            var shuffled = players.ToArray();
            Random.Shared.Shuffle(shuffled);

            var matches = new List<Match>(shuffled.Length / 2);
            for (int i = 0; i < shuffled.Length; i += 2)
            {
                matches.Add(new Match
                {
                    TournamentId = tournamentId,
                    Player1Id = shuffled[i].Id,
                    Player2Id = shuffled[i + 1].Id
                });
            }

            return matches;
        }
    }
}
