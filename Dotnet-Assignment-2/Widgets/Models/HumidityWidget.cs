using CommunityToolkit.Mvvm.ComponentModel;

namespace Dotnet_Assignment_2.Widgets.Models
{
    public partial class HumidityWidget : Widget
    {
        [ObservableProperty]
        private string humidityString = "— %";

        public HumidityWidget(bool enabled = false, int columnSpan = 1, int rowSpan = 1)
            : base("Humidity", "HumidityWidget", WidgetTypeEnum.General, enabled, columnSpan, rowSpan)
        {
            UpdateStringAction = () => { HumidityString = $"{Metric:F0} %"; };
        }
    }
}