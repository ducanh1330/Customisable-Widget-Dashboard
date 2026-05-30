using CommunityToolkit.Mvvm.ComponentModel;

namespace Dotnet_Assignment_2.Widgets.Models {
    public partial class CpuUsageWidget : Widget {
        [ObservableProperty]
        public partial string CpuUsageString { get; set; } = "";

        public CpuUsageWidget(bool enabled = false, int columnSpan = 1, int rowSpan = 1)
            : base("CPU Usage", "CpuUsageWidget", WidgetTypeEnum.System, enabled, columnSpan, rowSpan) {
            UpdateStringAction = () => { CpuUsageString = $"{Metric:F1}%"; };
        }
    }


}
