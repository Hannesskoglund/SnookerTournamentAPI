namespace SnookerTournamentAPI.Models
{
    public class TournamentRegistration
    {
        public int Id { get; set; }
        public int PlayerId { get; set; }
        public Player Player { get; set; } = null!;
        public int TournamentId { get; set; }
        public Tournament Tournament { get; set; } = null!;
    }
}
