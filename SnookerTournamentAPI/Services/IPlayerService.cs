using SnookerTournamentAPI.Models;
using SnookerTournamentAPIHannes.Services;

namespace SnookerTournamentAPI.Services
{
    public interface IPlayerService
    {
        Task<List<Player>> GetAllAsync();
        Task<Player?> GetByIdAsync(int id);
        Task<PlayerCreationResult> CreateAsync(Player player);
    }
}
