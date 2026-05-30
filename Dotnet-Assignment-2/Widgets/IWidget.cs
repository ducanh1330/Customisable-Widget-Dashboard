using CommunityToolkit.Mvvm.ComponentModel;
using Dotnet_Assignment_2.Widgets.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Dotnet_Assignment_2.Widgets
{
    public interface IWidget {
        string Name { get; set; }
        string TemplateKey { get; set; }
        bool Enabled { get; set; }
        int ColumnSpan { get; set; }
        int RowSpan { get; set; }
        int? ColumnPos { get; set; }
        int? RowPos { get; set; }

        Widget.WidgetTypeEnum WidgetType { get; }

        string ButtonText { get; set; }

        ObservableCollection<int> ColumnOptions { get; set; }
        ObservableCollection<int> RowOptions { get; set; }

        ICommand AddToDashboardCommand { get; }
        ICommand RemoveFromDashboardCommand { get; }
    }
}
