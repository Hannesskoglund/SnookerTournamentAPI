using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPIHannes.Services
{
    public enum PlayerCreationStatus
    {
        Success,
        EmailAlreadyExists,
        InvalidData,
        Error
    }
    public class PlayerCreationResult
    {
        public PlayerCreationStatus Status { get; init; }
        public Player? Player { get; init; }

        public static PlayerCreationResult Ok(Player player) =>
            new() { Status = PlayerCreationStatus.Success, Player = player };

        public static PlayerCreationResult Fail(PlayerCreationStatus status) =>
            new() { Status = status };
    }
}
