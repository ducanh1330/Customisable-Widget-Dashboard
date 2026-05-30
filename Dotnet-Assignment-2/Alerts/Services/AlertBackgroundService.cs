using Dotnet_Assignment_2.Database.Models;
using Dotnet_Assignment_2.Database.Services;
using Dotnet_Assignment_2.Services;
using Dotnet_Assignment_2.ViewModels;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Dotnet_Assignment_2.Alerts.Services {
    public class AlertBackgroundService(PerformanceMetricSampler performanceMetricSampler, AlertsService alertsService, AlertHistoryViewModel alertHistoryViewModel, DatabaseService databaseService) : BackgroundService {
        private PerformanceMetricSampler _performanceMetricSampler = performanceMetricSampler;
        private AlertsService _alertsService = alertsService;
        private AlertHistoryViewModel _alertHistoryViewModel = alertHistoryViewModel;
        private DatabaseService _databaseService = databaseService;

        protected override async Task ExecuteAsync(CancellationToken token) {
            while (!token.IsCancellationRequested) {
                DateTime currentTime = DateTime.Now;

                // Cpu usage alert
                if (_alertsService.CpuAlert.Enabled &&
                    currentTime > _alertsService.CpuAlert.NextAlert &&
                    _alertsService.CpuAlert.Threshold is not null &&
                    _performanceMetricSampler.CpuUsage > _alertsService.CpuAlert.Threshold) {

                    Debug.WriteLine("Sending CPU Alert");
                    NotificationService.SendNotification(_alertsService.CpuAlert);

                    // set new time
                    _alertsService.CpuAlert.NextAlert = currentTime.AddMinutes(_alertsService.CpuAlert.SnoozeDuration);

                    // Add alert to alert history
                    var log = DbAlertHistory.Create(_alertsService.CpuAlert, _performanceMetricSampler.CpuUsage, currentTime);
                    _alertHistoryViewModel.AddAlert(log);
                    await _databaseService.SaveLog(log);
                }

                // Ram usage alert
                if (_alertsService.RamAlert.Enabled &&
                    currentTime > _alertsService.RamAlert.NextAlert &&
                    _alertsService.RamAlert.Threshold is not null &&
                    _performanceMetricSampler.RamUsage > _alertsService.RamAlert.Threshold) {

                    Debug.WriteLine("Sending RAM Alert");
                    NotificationService.SendNotification(_alertsService.RamAlert);

                    // Set the new time
                    _alertsService.RamAlert.NextAlert = currentTime.AddMinutes(_alertsService.RamAlert.SnoozeDuration);

                    // Add alert to alert history
                    var log = DbAlertHistory.Create(_alertsService.RamAlert, _performanceMetricSampler.RamUsage, currentTime);
                    _alertHistoryViewModel.AddAlert(log);
                    await _databaseService.SaveLog(log);
                }

                // Storage usage alert
                if (_alertsService.StorageAlert.Enabled &&
                    currentTime > _alertsService.StorageAlert.NextAlert &&
                    _alertsService.StorageAlert.Threshold is not null &&
                    _performanceMetricSampler.StorageUsage > _alertsService.StorageAlert.Threshold) {
                    Debug.WriteLine("Sending Storage Alert");
                    NotificationService.SendNotification(_alertsService.StorageAlert);

                    // Set the new time
                    _alertsService.StorageAlert.NextAlert = currentTime.AddMinutes(_alertsService.StorageAlert.SnoozeDuration);

                    // Add alert to alert history
                    var log = DbAlertHistory.Create(_alertsService.StorageAlert, _performanceMetricSampler.StorageUsage, currentTime);
                    _alertHistoryViewModel.AddAlert(log);
                    await _databaseService.SaveLog(log);
                }

                // Network usage alert
                if (_alertsService.NetworkAlert.Enabled &&
                    currentTime > _alertsService.NetworkAlert.NextAlert &&
                    _alertsService.NetworkAlert.Threshold is not null &&
                    _performanceMetricSampler.NetworkUsage > _alertsService.NetworkAlert.Threshold * 1000f) { // multiply by 1000 to convert from Mbps to Kbps
                    Debug.WriteLine("Sending Network Alert");
                    NotificationService.SendNotification(_alertsService.NetworkAlert);

                    // Set the new time
                    _alertsService.NetworkAlert.NextAlert = currentTime.AddMinutes(_alertsService.NetworkAlert.SnoozeDuration);

                    // Add alert to alert history
                    var log = DbAlertHistory.Create(_alertsService.NetworkAlert, _performanceMetricSampler.NetworkUsage, currentTime);
                    _alertHistoryViewModel.AddAlert(log);
                    await _databaseService.SaveLog(log);
                }

                // Wait 500ms before checking again
                await Task.Delay(500, token);
            }
        }
    }
}
