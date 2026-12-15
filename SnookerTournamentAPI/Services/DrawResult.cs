using SnookerTournamentAPI.Models;

namespace SnookerTournamentAPI.Services
{
    public enum DrawStatus
    {
        Success,
        TournamentNotFound,
        TooFewPlayers,
        OddNumberOfPlayers
    }

    public class DrawResult
    {
        public DrawStatus Status { get; init; }
        public List<Match> Matches { get; init; } = new();
    }
}