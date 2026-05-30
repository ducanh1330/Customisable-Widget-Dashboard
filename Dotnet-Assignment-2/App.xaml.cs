using Dotnet_Assignment_2.Alerts.Services;
using Dotnet_Assignment_2.Database;
using Dotnet_Assignment_2.Database.Services;
using Dotnet_Assignment_2.Services;
using Dotnet_Assignment_2.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using System;
using System.Threading;


// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Dotnet_Assignment_2
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : Application
    {
        public static IServiceProvider? Services { get; private set; }
        private DispatcherQueue? _dispatcher;

        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            this.InitializeComponent();

            _dispatcher = null;

            // Setup dependency injection
            IServiceCollection services = new ServiceCollection();
            services.AddSingleton<AlertsService>();
            services.AddSingleton<DashboardSettingsViewModel>();
            services.AddTransient<DashboardViewModel>();
            services.AddTransient<AlertSettingsViewModel>();
            services.AddSingleton<AlertHistoryViewModel>();
            services.AddSingleton<IWidgetService, WidgetService>();
            services.AddSingleton<PerformanceMetricSampler>();
            // Create a singleton that initalises the dispatcher queue on first access
            // Factory lambda expression is used to delay the creation until the first request, where the dispatcher is available on the UI thread
            services.AddSingleton<DispatcherQueue>(provider => _dispatcher ?? DispatcherQueue.GetForCurrentThread());

            // Background services
            services.AddHostedService<MetricUpdaterBackgroundService>();
            services.AddHostedService<AlertBackgroundService>();

            //services.AddDbContext<DashboardDbContext>();
            services.AddDbContextFactory<DashboardDbContext>();
            services.AddSingleton<DatabaseService>();

            Services = services.BuildServiceProvider();

            // Call the constructors of the singletons with slow constructors to avoid loading in the app
            _ = Services.GetRequiredService<DashboardSettingsViewModel>();
            _ = Services.GetRequiredService<IWidgetService>();
            _ = Services.GetRequiredService<PerformanceMetricSampler>();

            // Initalise the database
            var dbService = Services.GetRequiredService<DatabaseService>();
            dbService.LoadDashboard();
        }

        /// <summary>
        /// Invoked when the application is launched.
        /// </summary>
        /// <param name="args">Details about the launch request and process.</param>
        protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
        {
            m_window = new MainWindow();
            m_window.Closed += OnWindowClosed;
            m_window.Activate();

            _dispatcher = m_window.DispatcherQueue;
            Services!.GetRequiredService<DispatcherQueue>();
            
            var hostedServices = Services!.GetServices<IHostedService>();
            // Run all background services
            foreach (var hostedService in hostedServices) {
                hostedService.StartAsync(CancellationToken.None);
            }
        }
        
        private void OnWindowClosed(object sender, WindowEventArgs e) {
            Services!.GetRequiredService<DatabaseService>().SaveDashboard();
        }

        private Window? m_window;
    }
}
