using CommunityToolkit.Mvvm.ComponentModel;


namespace Dotnet_Assignment_2.Widgets.Models
{
    public partial class StorageUsageWidget : Widget
    {
        [ObservableProperty]
        public partial string StorageUsageString { get; set; } = "";

        public StorageUsageWidget(bool enabled = false, int columnSpan = 1, int rowSpan = 1)
            : base("Storage Usage", "StorageUsageWidget", WidgetTypeEnum.System, enabled, columnSpan, rowSpan)
        {
            UpdateStringAction = () => { StorageUsageString = $"{Metric:F1}%"; };
        }
    }


}
