using Dotnet_Assignment_2.Widgets;
using Dotnet_Assignment_2.Widgets.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;


namespace Dotnet_Assignment_2.Services {
    public partial class WidgetTemplateSelector : DataTemplateSelector {
        protected override DataTemplate SelectTemplateCore(object item) {
            // Convert object to widget
            Widget widget = (Widget)item;

            string templateKey = widget.GetType().Name;
            Application.Current.Resources.TryGetValue(templateKey, out var templateObj);
            
            return (DataTemplate)templateObj;
        }

        protected override DataTemplate SelectTemplateCore(object item, DependencyObject container) {
            // Convert object to widget
            IWidget? widget = (IWidget)item;
            if (widget is null) return base.SelectTemplateCore(item);

            string templateKey = widget.GetType().Name;
            Application.Current.Resources.TryGetValue(templateKey, out var templateObj);

            return (DataTemplate)templateObj;
        }
    }

}
