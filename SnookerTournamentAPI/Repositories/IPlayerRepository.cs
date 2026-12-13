using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Repositories
{
    public interface IPlayerRepository
    {
        Task<List<Player>> GetAllAsync();
        Task<Player?> GetByIdAsync(int id);
        Task<bool> EmailExistsAsync(string email);
        Task AddAsync(Player player);
    }
}
