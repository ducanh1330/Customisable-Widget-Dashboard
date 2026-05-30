using Dotnet_Assignment_2.Pages;
using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.ApplicationSettings;
using WinRT.Interop;

namespace Dotnet_Assignment_2
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window {
        private readonly AppWindow _appWindow;
        public MainWindow() {
            this.InitializeComponent();

            var hWnd = WindowNative.GetWindowHandle(this);
            var windowId = Win32Interop.GetWindowIdFromWindow(hWnd);
            _appWindow = AppWindow.GetFromWindowId(windowId);

            _appWindow.TitleBar.ExtendsContentIntoTitleBar = true;
            _appWindow.TitleBar.ButtonBackgroundColor = Colors.Transparent;
            _appWindow.TitleBar.ButtonInactiveBackgroundColor = Colors.Transparent;

            MainNavigation.SelectedItem = MainNavigation.MenuItems[0];
        }

        private void MainNavigation_SelectionChanged(object sender, NavigationViewSelectionChangedEventArgs args) {
            // Get the item selected from the navigation menu
            var selectedItem = (NavigationViewItem)args.SelectedItem;

            // Swap the content frame depending on what was selected
            switch (selectedItem.Tag.ToString()) {
                case "DashboardHome":
                    WindowFrame.Navigate(typeof(DashboardPage));
                    break;
                case "DashboardSettings":
                    WindowFrame.Navigate(typeof(DashboardSettingsPage));
                    break;
                case "Alerts":
                    WindowFrame.Navigate(typeof(AlertsPage));
                    break;
                case "AlertLogs":
                    WindowFrame.Navigate(typeof(AlertHistoryPage));
                    break;
            }
        }
    }
}
