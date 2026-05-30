using CommunityToolkit.Mvvm.ComponentModel;
using Dotnet_Assignment_2.Alerts.Models;
using Dotnet_Assignment_2.Alerts.Services;
using Dotnet_Assignment_2.Database.Models;
using Dotnet_Assignment_2.Services;
using Dotnet_Assignment_2.Widgets.Models;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;


namespace Dotnet_Assignment_2.ViewModels {
    public class AlertHistoryViewModel {
        public ObservableCollection<DbAlertHistory> DbAlertLogs { get; } = new ObservableCollection<DbAlertHistory>();

        public void AddAlert(DbAlertHistory alertLog) {
            DbAlertLogs.Add(alertLog);
        }
    }
}
