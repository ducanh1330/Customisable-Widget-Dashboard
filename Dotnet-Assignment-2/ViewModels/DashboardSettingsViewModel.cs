using Dotnet_Assignment_2.Services;
using Dotnet_Assignment_2.Widgets.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using Dotnet_Assignment_2.Widgets;

namespace Dotnet_Assignment_2.ViewModels {
    public partial class DashboardSettingsViewModel : ObservableObject {
        private readonly CancellationTokenSource _cts = new();

        private readonly IWidgetService _widgetService;

        private ObservableCollection<Widget>? _systemWidgets;
        private ObservableCollection<Widget>? _generalWidgets;
        private ObservableCollection<TextWidget>? _textWidgets;
        public ObservableCollection<Widget> SystemWidgets => _systemWidgets ??= new ObservableCollection<Widget>(_widgetService.GetAllWidgets().OfType<Widget>().Where(w => w.WidgetType == Widget.WidgetTypeEnum.System));
        public ObservableCollection<Widget> GeneralWidgets => _generalWidgets ??= new ObservableCollection<Widget>(_widgetService.GetAllWidgets().OfType<Widget>().Where(w => w.WidgetType == Widget.WidgetTypeEnum.General));
        public ObservableCollection<TextWidget> TextWidgets => _textWidgets ??= new ObservableCollection<TextWidget>(_widgetService.GetAllWidgets().OfType<TextWidget>().Where(w => w.WidgetType == Widget.WidgetTypeEnum.Text));

        private int _columns;
        public int Columns { 
            get => _columns;
            set {
                if(Columns != value) {
                    _columns = value;
                    OnPropertyChanged();
                    UpdateWidgetColumns(_columns);
                }
            }
        }

        private int _rows;
        public int Rows { 
            get => _rows;
            set {
                if (Rows != value) {
                    _rows = value;
                    OnPropertyChanged();
                    UpdateWidgetRows(_rows);
                }
            } 
        }

        public ObservableCollection<int> ColumnOptions { get; } = [1, 2, 3, 4];
        public ObservableCollection<int> RowOptions { get; } = [1, 2, 3, 4, 5, 6];

        public DashboardSettingsViewModel(IWidgetService widgetService) {
            _widgetService = widgetService;

            Rows = 3;
            Columns = 4;
            
            UpdateWidgetColumns(Columns);
            UpdateWidgetRows(Rows);
        }

        private static void GenerateArray(int num, ObservableCollection<int> arr) {
            arr.Clear();
            for (int i = 1; i < num+1; i++) {
                arr.Add(i);
            }
        }

        private void UpdateWidgetColumns(int num) {
            foreach (IWidget widget in _widgetService.GetAllWidgets()) {
                GenerateArray(num, widget.ColumnOptions);
            }
        }

        private void UpdateWidgetRows(int num) {
            foreach (IWidget widget in _widgetService.GetAllWidgets()) {
                GenerateArray(num, widget.RowOptions);
            }
        }
    }
}
