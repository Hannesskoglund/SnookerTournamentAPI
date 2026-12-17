using SnookerTournamentAPI.Models;
using SnookerTournamentAPI.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SnookerTournamentAPI.IntegrationTests
{
    public class NotificationFake : INotificationService
    {
        public List<Player> Notifications { get; } = new();
        public int Count => Notifications.Count;
        public Task SendRegistrationConfirmationAsync(Player player)
        {
            Notifications.Add(player);
            return Task.CompletedTask;
        }

        public void ResetNotifications()
        {
            Notifications.Clear();
        }
    }
}
