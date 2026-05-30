using Dotnet_Assignment_2.ViewModels;
using Dotnet_Assignment_2.Widgets.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Dotnet_Assignment_2.Pages {
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class DashboardSettingsPage : Page {
        public DashboardSettingsViewModel ViewModel { get; }

        public DashboardSettingsPage() {
            InitializeComponent();
            ViewModel = App.Services!.GetRequiredService<DashboardSettingsViewModel>();
            DataContext = ViewModel;
            this.Loaded += DashboardSettingsPage_Loaded;
        }

        private void DashboardSettingsPage_Loaded(object sender, RoutedEventArgs e) {
            var vm = (DashboardSettingsViewModel)this.DataContext;
        }

        private void CloseFlyout_Click(object sender, object e) {
            var button = (Button)sender;
            // Overly convoluted way to get the popup from the button inside the flyout
            var popup = (Popup)(((FlyoutPresenter)((StackPanel)button.Parent).Parent).Parent);
            Debug.WriteLine(popup.GetType());
            popup.IsOpen = false;
        }
    }
}
