using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dotnet_Assignment_2.Database.Models;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;


namespace Dotnet_Assignment_2.Widgets.Models {
    public abstract partial class Widget : ObservableObject, IWidget {
        public string Name { get; set; }
        public string TemplateKey { get; set; }
        public bool Enabled { get; set; }
        public int ColumnSpan { get; set; }
        public int RowSpan { get; set; }

        [ObservableProperty]
        public partial int? ColumnPos { get; set; } = null;
        [ObservableProperty]
        public partial int? RowPos { get; set; } = null;

        public WidgetTypeEnum WidgetType { get; }
        public Action? UpdateStringAction { get; set; }
        public Action? UpdateBarAction { get; set; }

        [ObservableProperty]
        public partial float Metric { get; set; } = 0f;

        [ObservableProperty]
        public partial string ButtonText { get; set; }

        public ObservableCollection<int> ColumnOptions { get; set; } = [];
        public ObservableCollection<int> RowOptions { get; set; } = [];

        public ICommand AddToDashboardCommand { get; }
        public ICommand RemoveFromDashboardCommand { get; }

        public Widget(string name, string templateKey, WidgetTypeEnum widgetType, bool enabled, int columnSpan = 1, int rowSpan = 1) {
            Name = name;
            TemplateKey = templateKey;
            WidgetType = widgetType;
            Enabled = enabled;
            ColumnSpan = columnSpan;
            RowSpan = rowSpan;
            ButtonText = "Add Widget";

            AddToDashboardCommand = new RelayCommand(AddToDashboard);
            RemoveFromDashboardCommand = new RelayCommand(RemoveFromDashboard);
        }
        public enum WidgetTypeEnum {
            System,
            General,
            Text
        }

        private void AddToDashboard() {
            if(Enabled == false) {
                if (ColumnPos is null || RowPos is null) {
                    // Handle the combo boxes not being filled
                    return;
                }

                Enabled = true;
                Debug.WriteLine($"Adding widget: {Name} ({ColumnPos}, {RowPos}");
            } 
        }

        private void RemoveFromDashboard() {
            Enabled = false;
            ColumnPos = null;
            RowPos = null;
        }

        public void LoadWidget(DbWidget dbWidget) {
            Enabled = dbWidget.Enabled;
            ColumnPos = dbWidget.ColumnPosition;
            RowPos = dbWidget.RowPosition;
        }
    }
}
