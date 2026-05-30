using Dotnet_Assignment_2.Alerts.Services;
using Dotnet_Assignment_2.Database.Models;
using Dotnet_Assignment_2.Services;
using Dotnet_Assignment_2.ViewModels;
using Dotnet_Assignment_2.Widgets.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Windows.Storage;

namespace Dotnet_Assignment_2.Database.Services {
    public class DatabaseService {
        private readonly IDbContextFactory<DashboardDbContext> _dbFactory;
        private readonly IWidgetService _widgetService;
        private readonly AlertsService _alertsService;
        private readonly DashboardSettingsViewModel _dashboardSettingsViewModel;
        private readonly AlertHistoryViewModel _alertHistoryViewModel;
        public DatabaseService(IDbContextFactory<DashboardDbContext> dbFactory, IWidgetService widgetService, AlertsService alertsService, DashboardSettingsViewModel dashboardSettingsViewModel, AlertHistoryViewModel alertHistoryViewModel) {
            _dbFactory = dbFactory;
            _widgetService = widgetService;
            _alertsService = alertsService;
            _dashboardSettingsViewModel = dashboardSettingsViewModel;
            _alertHistoryViewModel = alertHistoryViewModel;
            // A factory has to be used instead of passing dbcontext directly to ensure thread safety
            var db = _dbFactory.CreateDbContext();

            var localFolder = ApplicationData.Current.LocalFolder.Path;
            Debug.WriteLine($"Database path: {localFolder}");
            db.Database.EnsureCreated();

            // Add default data if the database is empty
            if (!db.Widgets.Any()) {
                db.Widgets.AddRange(
                    new DbWidget { Name = "CpuUsageWidget", Enabled = true, ColumnPosition = 1, RowPosition = 2 }, 
                    new DbWidget { Name = "RamUsageWidget", Enabled = true, ColumnPosition = 2, RowPosition = 2 }, 
                    new DbWidget { Name = "StorageUsageWidget", Enabled = true, ColumnPosition = 3, RowPosition = 2}, 
                    new DbWidget { Name = "NetworkUsageWidget", Enabled = true, ColumnPosition = 4, RowPosition = 2}
                );

                // Add text alert
                db.TextWidgets.Add(
                    new DbTextWidget { Name = "TextWidget2x1", Enabled = true, ColumnPosition = 2, RowPosition = 1, Text = "My Dashboard" }
                );

                // Add alerts
                db.Alerts.AddRange(
                    new DbAlert { Name = "Cpu", Threshold = null, Enabled = false },
                    new DbAlert { Name = "Ram", Threshold = null, Enabled = false },
                    new DbAlert { Name = "Storage", Threshold = null, Enabled = false },
                    new DbAlert { Name = "Network", Threshold = null, Enabled = false }
                );

                db.DashboardSettings.Add(new DbDashboardSettings(4, 3));
                db.SaveChanges();
            }
        }

        public void LoadDashboard() {
            var db = _dbFactory.CreateDbContext();
            var DbWidgets = db.Widgets.ToDictionary(widget => widget.Name, widget => widget);
            var DbTextWidgets = db.TextWidgets.ToDictionary(widget => widget.Name, widget => widget);
            var widgets = _widgetService.GetAllWidgets();

            _dashboardSettingsViewModel.Columns = db.DashboardSettings.First().Columns;
            _dashboardSettingsViewModel.Rows = db.DashboardSettings.First().Rows;

            // Load Standard widgets
            foreach (Widget widget in widgets.OfType<Widget>()) {
                if (!DbWidgets.TryGetValue(widget.TemplateKey, out var dbWidget)) continue;
                Debug.WriteLine($"Loading widget: {widget.Name} ({dbWidget.ColumnPosition}, {dbWidget.RowPosition})");
                widget.LoadWidget(dbWidget);
            }

            foreach (TextWidget widget in widgets.OfType<TextWidget>()) {
                if (!DbTextWidgets.TryGetValue(widget.TemplateKey, out var dbWidget)) continue;
                Debug.WriteLine($"Loading widget: {widget.Name} ({dbWidget.ColumnPosition}, {dbWidget.RowPosition}) with text: {dbWidget.Text}");
                widget.LoadWidget(dbWidget);
            }

            // Load alerts
            var cpuAlert = db.Alerts.FirstOrDefault(a => a.Name == "Cpu") ?? throw new Exception("Cant select Cpu alert");
            _alertsService.CpuAlert.Load(cpuAlert);

            var ramAlert = db.Alerts.FirstOrDefault(a => a.Name == "Ram") ?? throw new Exception("Cant select Ram alert");
            _alertsService.RamAlert.Load(ramAlert);

            var storageAlert = db.Alerts.FirstOrDefault(a => a.Name == "Storage") ?? throw new Exception("Cant select Storage alert");
            _alertsService.StorageAlert.Load(storageAlert);

            var networkAlert = db.Alerts.FirstOrDefault(a => a.Name == "Network") ?? throw new Exception("Cant select Network alert");
            _alertsService.NetworkAlert.Load(networkAlert);

            // Load alert history
            var alertHistory = db.AlertHistory.OrderByDescending(a => a.Time).ToList();
            foreach (var alert in alertHistory) {
                _alertHistoryViewModel.AddAlert(alert);
            }
        }

        public void SaveDashboard() {
            Debug.WriteLine("Saving dashboard to database...");
            var db = _dbFactory.CreateDbContext();
            var DbWidgets = db.Widgets.ToDictionary(widget => widget.Name, widget => widget);
            var DbTextWidgets = db.TextWidgets.ToDictionary(widget => widget.Name, widget => widget);

            // Save all standard widgets to the DB
            foreach (Widget widget in _widgetService.GetAllWidgets().OfType<Widget>()) {
                if (DbWidgets.TryGetValue(widget.TemplateKey, out var dbWidget)) {
                    dbWidget.UpdateFromWidget(widget);
                } else {
                    Debug.WriteLine($"Adding new widget: {widget.Name}");
                    db.Widgets.Add(new DbWidget {
                        Name = widget.TemplateKey,
                        Enabled = widget.Enabled,
                        ColumnPosition = widget.ColumnPos,
                        RowPosition = widget.RowPos
                    });
                }
                Debug.WriteLine($"Saving widget: {widget.Name} ({widget.ColumnPos}, {widget.RowPos})");
            }

            // Save Text Widgets
            foreach (TextWidget widget in _widgetService.GetAllWidgets().OfType<TextWidget>()) {
                if (DbTextWidgets.TryGetValue(widget.TemplateKey, out var dbWidget)) {
                    dbWidget.UpdateFromWidget(widget);
                } else {
                    Debug.WriteLine($"Adding new widget: {widget.Name}");
                    db.TextWidgets.Add(new DbTextWidget {
                        Name = widget.TemplateKey,
                        Enabled = widget.Enabled,
                        ColumnPosition = widget.ColumnPos,
                        RowPosition = widget.RowPos,
                        Text = widget.Text
                    });
                }
                Debug.WriteLine($"Saving widget: {widget.Name} ({widget.ColumnPos}, {widget.RowPos}) with text: {widget.Text}");
            }

            // Save rows and columns
            db.DashboardSettings.First().Columns = _dashboardSettingsViewModel.Columns;
            db.DashboardSettings.First().Rows = _dashboardSettingsViewModel.Rows;


            // Save the Alerts
            var cpuAlert = db.Alerts.FirstOrDefault(a => a.Name == "Cpu") ?? throw new Exception("Cant select Cpu alert");
            cpuAlert.Update(_alertsService.CpuAlert);

            var ramAlert = db.Alerts.FirstOrDefault(a => a.Name == "Ram") ?? throw new Exception("Cant select Ram alert");
            ramAlert.Update(_alertsService.RamAlert);

            var storageAlert = db.Alerts.FirstOrDefault(a => a.Name == "Storage") ?? throw new Exception("Cant select Storage alert");
            storageAlert.Update(_alertsService.StorageAlert);

            var networkAlert = db.Alerts.FirstOrDefault(a => a.Name == "Network") ?? throw new Exception("Cant select Network alert");
            networkAlert.Update(_alertsService.NetworkAlert);

            db.SaveChanges();
        }

        public async Task SaveLog(DbAlertHistory dbAlertLog) {
            Debug.WriteLine("Saving log");
            var db = _dbFactory.CreateDbContext();
            await db.AlertHistory.AddAsync(dbAlertLog);
            await db.SaveChangesAsync();
        }
    }
}
