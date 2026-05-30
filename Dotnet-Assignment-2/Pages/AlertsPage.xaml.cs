using Dotnet_Assignment_2.Alerts.Models;
using Dotnet_Assignment_2.ViewModels;
using Microsoft.Extensions.DependencyInjection;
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

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Dotnet_Assignment_2.Pages {
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class AlertsPage : Page {
        public AlertSettingsViewModel ViewModel { get; }
        public AlertsPage() {
            ViewModel = App.Services!.GetRequiredService<AlertSettingsViewModel>();
            DataContext = ViewModel;
            InitializeComponent();
        }

        // Validate text entry
        private void ThresholdTextBox_TextChanged(object sender, TextChangedEventArgs args) {
            string errorTxt = "";
            TextBox textBox = (TextBox)sender;

            // Handle textbox being empty
            if (String.IsNullOrEmpty(textBox.Text)) {
                ErrorMessage.Visibility = Visibility.Collapsed;
                return;
            }

            if (textBox.Text.All(char.IsDigit) && Int32.TryParse(textBox.Text, out var input)) {
                ErrorMessage.Visibility = Visibility.Collapsed;
                return;
            } else {
                errorTxt = $"Error: The threshold for atleast one alert is invalid.";
            }

            ErrorText.Text = errorTxt;
            ErrorMessage.Visibility = Visibility.Visible;
        }
    }
}
