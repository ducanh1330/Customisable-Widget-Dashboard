using Dotnet_Assignment_2.Widgets;
using Dotnet_Assignment_2.Widgets.Models;
using System.Collections.ObjectModel;


namespace Dotnet_Assignment_2.Services {
    public class WidgetService : IWidgetService {
        private readonly ObservableCollection<IWidget> _widgets;

        public WidgetService() {
            // Initalise all widgets here
            _widgets = [
                new CpuUsageWidget(false),
                new RamUsageWidget(false),
                new StorageUsageWidget(false),
                new NetworkUsageWidget(false),
                new TemperatureWidget(false),
                new HumidityWidget(false),
                new WindSpeedWidget(false),
                new AirPressureWidget(false),
                new TextWidget2x1(false),
                new TextWidget1x1(false),
                new TextWidget2x1Ver2(false),
                new TextWidget1x1Ver2(false)
            ];
        }

        // Exposed through public functions to avoid the underlying datastructures from being modified
        public ObservableCollection<IWidget> GetAllWidgets() => _widgets;
    }
}
