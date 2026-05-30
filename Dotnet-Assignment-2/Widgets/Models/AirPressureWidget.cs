using CommunityToolkit.Mvvm.ComponentModel;

namespace Dotnet_Assignment_2.Widgets.Models
{
    public partial class AirPressureWidget : Widget
    {
        [ObservableProperty]
        private string airPressureString = "— hPa";

        public AirPressureWidget(bool enabled = false, int columnSpan = 1, int rowSpan = 1)
            : base("Air Pressure", "AirPressureWidget", WidgetTypeEnum.General, enabled, columnSpan, rowSpan)
        {
            UpdateStringAction = () => { AirPressureString = $"{Metric:F0} hPa"; };
        }
    }
}
