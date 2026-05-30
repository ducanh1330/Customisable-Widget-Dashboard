using CommunityToolkit.Mvvm.ComponentModel;

namespace Dotnet_Assignment_2.Widgets.Models {
    public partial class TextWidget2x1(bool enabled = false, int columnSpan = 2, int rowSpan = 1) : TextWidget("Text Widget 2x1", "TextWidget2x1", Widget.WidgetTypeEnum.Text, enabled, columnSpan, rowSpan) {
    }
    public partial class TextWidget1x1(bool enabled = false, int columnSpan = 1, int rowSpan = 1) : TextWidget("Text Widget 1x1", "TextWidget1x1", Widget.WidgetTypeEnum.Text, enabled, columnSpan, rowSpan) {
    }

    public partial class TextWidget2x1Ver2(bool enabled = false, int columnSpan = 2, int rowSpan = 1) : TextWidget("Text Widget 2x1 Version 2", "TextWidget2x1Ver2", Widget.WidgetTypeEnum.Text, enabled, columnSpan, rowSpan) {
    }

    public partial class TextWidget1x1Ver2(bool enabled = false, int columnSpan = 1, int rowSpan = 1) : TextWidget("Text Widget 1x1 Version 2", "TextWidget1x1Ver2", Widget.WidgetTypeEnum.Text, enabled, columnSpan, rowSpan) {
    }
}
