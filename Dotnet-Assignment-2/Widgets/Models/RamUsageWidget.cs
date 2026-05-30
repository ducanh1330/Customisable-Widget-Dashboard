using CommunityToolkit.Mvvm.ComponentModel;


namespace Dotnet_Assignment_2.Widgets.Models
{
    public partial class RamUsageWidget : Widget
    {
        [ObservableProperty]
        public partial string RamUsageString { get; set; } = "";

        public RamUsageWidget(bool enabled = false, int columnSpan = 1, int rowSpan = 1)
            : base("RAM Usage", "RamUsageWidget", WidgetTypeEnum.System, enabled, columnSpan, rowSpan)
        {
            // Assuming base.Widget exposes `Metric` as the current % value
            UpdateStringAction = () =>
            {
                RamUsageString = $"{Metric:F1}%";
            };
        }
    }
}
