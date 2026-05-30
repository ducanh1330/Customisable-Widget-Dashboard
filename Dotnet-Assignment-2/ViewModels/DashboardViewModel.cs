using CommunityToolkit.Mvvm.ComponentModel;
using Dotnet_Assignment_2.Alerts.Models;
using Dotnet_Assignment_2.Services;
using Dotnet_Assignment_2.Widgets;
using Dotnet_Assignment_2.Widgets.Models;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Linq;


namespace Dotnet_Assignment_2.ViewModels {
    public partial class DashboardViewModel : ObservableObject {
        // DI services
        private readonly IWidgetService _widgetService;

        private ObservableCollection<IWidget>? _enabledWidgets;
        public ObservableCollection<IWidget> EnabledWidgets => _enabledWidgets ??= new ObservableCollection<IWidget>(_widgetService.GetAllWidgets().Where(w => w.Enabled == true));

        public DashboardViewModel() {
            _widgetService = App.Services!.GetRequiredService<IWidgetService>();
        }


    }
}
