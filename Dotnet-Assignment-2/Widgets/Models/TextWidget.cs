using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Dotnet_Assignment_2.Database.Models;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;


namespace Dotnet_Assignment_2.Widgets.Models {
    public abstract partial class TextWidget : ObservableObject, IWidget {
        public string Name { get; set; }
        public string TemplateKey { get; set; }
        public bool Enabled { get; set; }
        public int ColumnSpan { get; set; }
        public int RowSpan { get; set; }

        [ObservableProperty]
        public partial int? ColumnPos { get; set; } = null;
        [ObservableProperty]
        public partial int? RowPos { get; set; } = null;

        public Widget.WidgetTypeEnum WidgetType { get; }

        [ObservableProperty]
        public partial string Text { get; set; } = "";

        [ObservableProperty]
        public partial string ButtonText { get; set; }

        public ObservableCollection<int> ColumnOptions { get; set; } = [];
        public ObservableCollection<int> RowOptions { get; set; } = [];

        public ICommand AddToDashboardCommand { get; }
        public ICommand RemoveFromDashboardCommand { get; }

        public TextWidget(string name, string templateKey, Widget.WidgetTypeEnum widgetType, bool enabled, int columnSpan = 1, int rowSpan = 1) {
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

        public void LoadWidget(DbTextWidget dbWidget) {
            Enabled = dbWidget.Enabled;
            ColumnPos = dbWidget.ColumnPosition;
            RowPos = dbWidget.RowPosition;
            Text = dbWidget.Text;
        }
    }
}
