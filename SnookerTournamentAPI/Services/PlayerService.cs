using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Repositories;
using SnookerTournamentAPIHannes.Services;

namespace SnookerTournamentAPI.Services
{
    public class PlayerService : IPlayerService
    {
        private readonly IPlayerRepository _repository;

        public PlayerService(IPlayerRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Player>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Player?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<PlayerCreationResult> CreateAsync(Player player)
        {

            player.Email = player.Email.Trim().ToLowerInvariant();
            if (await _repository.EmailExistsAsync(player.Email))
            {
                return PlayerCreationResult.Fail(PlayerCreationStatus.EmailAlreadyExists);
            }
            await _repository.AddAsync(player);
            return PlayerCreationResult.Ok(player);
        }
    }
    
}
