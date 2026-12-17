using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Services;

namespace SnookerTournamentAPIHannes.Services
{
    public class NotificationService : INotificationService
    {
        public Task SendRegistrationConfirmationAsync(Player player)
        {
            return Task.CompletedTask;
        }
    }
}
