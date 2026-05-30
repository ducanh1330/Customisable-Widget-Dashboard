using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Dotnet_Assignment_2.ViewModels;
using System.ComponentModel;
using Dotnet_Assignment_2.Widgets.Models;
using Dotnet_Assignment_2.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
using Dotnet_Assignment_2.Widgets;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Dotnet_Assignment_2.Pages {
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class DashboardPage : Page {
        public DashboardViewModel ViewModel { get; }
        public DashboardPage() {
            ViewModel = App.Services!.GetRequiredService<DashboardViewModel>();
            DataContext = ViewModel;

            var dashboardSettings = App.Services!.GetRequiredService<DashboardSettingsViewModel>();
            InitializeComponent();

            SetGridRowsAndColumns(dashboardSettings.Columns, dashboardSettings.Rows);

            foreach (var widget in ViewModel.EnabledWidgets) {
                if (widget is null || widget.ColumnPos is null || widget.RowPos is null) continue;
                InsertWidget(widget, (int)widget.ColumnPos-1, (int)widget.RowPos-1, widget.ColumnSpan, widget.RowSpan);
            }
        }

        /// <summary>
        /// A function to programatically set the grid size so users can define their own dashboard density
        /// </summary>
        /// <param name="columns"></param>
        /// <param name="rows"></param>
        private void SetGridRowsAndColumns(int columns, int rows) {
            // Clear columns and rows
            ContentGrid.ColumnDefinitions.Clear();
            ContentGrid.RowDefinitions.Clear();

            // Clear children from the grid
            ContentGrid.Children.Clear();

            // Add columns
            for (int i = 0; i < columns; i++) {
                ColumnDefinition column = new() {
                    Width = new GridLength(1, GridUnitType.Star),
                };
                
                ContentGrid.ColumnDefinitions.Add(column);
            }

            // Add rows
            for (int i = 0; i < rows; i++) {
                RowDefinition row = new() {
                    Height = new GridLength(1, GridUnitType.Star)
                };

                ContentGrid.RowDefinitions.Add(row);
            }
        }

        /// <summary>
        /// Inserts a widget into the grid at a specified row and column. 
        /// Widgets are expected to be inside  for scaling.
        /// </summary>
        /// <param name="widget"></param>
        /// <param name="column"></param>
        /// <param name="row"></param>
        /// <param name="columnSpan"></param>
        /// <param name="rowSpan"></param>
        private void InsertWidget(IWidget widget, int column, int row, int columnSpan = 1, int rowSpan = 1) {
            var contentPresenter = new ContentPresenter {
                Content = widget,
                ContentTemplateSelector = (DataTemplateSelector)App.Current.Resources["WidgetSelector"]
            };

            Grid.SetColumn(contentPresenter, column);
            Grid.SetRow(contentPresenter, row);
            Grid.SetColumnSpan(contentPresenter, columnSpan);
            Grid.SetRowSpan(contentPresenter, rowSpan);

            ContentGrid.Children.Add(contentPresenter);
        }
    }
}
