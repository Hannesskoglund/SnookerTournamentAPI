namespace SnookerTournamentAPI.Models
{
    public class Tournament
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<TournamentRegistration> Registrations
        { get; set; } = new List<TournamentRegistration>();
    }
}
