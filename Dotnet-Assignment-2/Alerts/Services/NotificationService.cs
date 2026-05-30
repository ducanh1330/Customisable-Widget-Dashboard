using Dotnet_Assignment_2.Alerts.Models;
using Microsoft.Windows.AppNotifications;
using Microsoft.Windows.AppNotifications.Builder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dotnet_Assignment_2.Alerts.Services
{
    public static class NotificationService {
        public static void SendNotification(Alert alert) {
            AppNotification notification = new AppNotificationBuilder()
                .AddText($"{alert.Name} Alert")
                .AddText($"{alert.Name} has exceeded {alert.Threshold}{alert.Symbol}!")
                .BuildNotification();

            AppNotificationManager.Default.Show(notification);
        }
    }
}
