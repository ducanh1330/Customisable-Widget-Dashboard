using CommunityToolkit.Mvvm.ComponentModel;
using Dotnet_Assignment_2.Alerts.Models;
using Dotnet_Assignment_2.Alerts.Services;
using Dotnet_Assignment_2.Services;
using Dotnet_Assignment_2.Widgets.Models;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;


namespace Dotnet_Assignment_2.ViewModels {
    public class AlertSettingsViewModel (AlertsService alertsService) {
        public Alert CpuAlert { get; } = alertsService.CpuAlert;
        public Alert RamAlert { get; } = alertsService.RamAlert;
        public Alert StorageAlert { get; } = alertsService.StorageAlert;
        public Alert NetworkAlert { get; } = alertsService.NetworkAlert;
    }
}
