using CommunityToolkit.Mvvm.ComponentModel;


namespace Dotnet_Assignment_2.Widgets.Models
{
    public partial class NetworkUsageWidget : Widget
    {
        [ObservableProperty]
        public partial string NetworkUsageString { get; set; } = "";

        public NetworkUsageWidget(bool enabled = false, int columnSpan = 1, int rowSpan = 1)
            : base("Storage Usage", "NetworkUsageWidget", WidgetTypeEnum.System, enabled, columnSpan, rowSpan)
        {
            UpdateStringAction = () => { NetworkUsageString = $"{Metric:F1} Kbps"; };
        }
    }


}
