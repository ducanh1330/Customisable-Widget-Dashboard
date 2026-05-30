using CommunityToolkit.Mvvm.ComponentModel;

namespace Dotnet_Assignment_2.Widgets.Models
{
    public partial class TemperatureWidget : Widget
    {
        [ObservableProperty]
        private string temperatureString = "— °C";

        public TemperatureWidget(bool enabled = false, int columnSpan = 1, int rowSpan = 1)
            : base("Temperature", "TemperatureWidget", WidgetTypeEnum.General, enabled, columnSpan, rowSpan)
        {

            UpdateStringAction = () => { TemperatureString = $"{Metric:F1} °C"; };
        }
    }
}