using CommunityToolkit.Mvvm.ComponentModel;

namespace Dotnet_Assignment_2.Widgets.Models
{
    public partial class WindSpeedWidget : Widget
    {
        [ObservableProperty]
        private string windSpeedString = "— m/s";

        public WindSpeedWidget(bool enabled = false, int columnSpan = 1, int rowSpan = 1)
            : base("Wind Speed", "WindSpeedWidget", WidgetTypeEnum.General, enabled, columnSpan, rowSpan)
        {
            UpdateStringAction = () => { WindSpeedString = $"{Metric:F1} m/s"; };
        }
    }
}
