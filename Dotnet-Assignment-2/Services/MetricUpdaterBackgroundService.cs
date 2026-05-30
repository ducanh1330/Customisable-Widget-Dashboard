using Dotnet_Assignment_2.Widgets.Models;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Dispatching;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Windows.Graphics.Printing.PrintTicket;
using Windows.Networking.Connectivity;

namespace Dotnet_Assignment_2.Services
{
    public partial class MetricUpdaterBackgroundService(PerformanceMetricSampler performanceMetricSampler, IWidgetService widgetService) : BackgroundService
    {
        private readonly PerformanceMetricSampler _performanceMetricSampler = performanceMetricSampler;
        private readonly IWidgetService _widgetService = widgetService;
        private float _cpuUsage;
        private float _ramUsage;
        private float _storageUsage;
        private float _networkUsage;
        private float _temperature;
        private float _humidity;
        private float _windSpeed;
        private float _airPressure;

        protected override async Task ExecuteAsync(CancellationToken token)
        {
            var dispatcher = App.Services!.GetRequiredService<DispatcherQueue>() ??
                throw new InvalidOperationException("DispatcherQueue is not available.");

            // Fetch weather data immediately on startup
            var weatherData = await _performanceMetricSampler.GetWeatherDataAsync("Sydney");

            _temperature = weatherData.temperature;
            _humidity = weatherData.humidity;
            _windSpeed = weatherData.windSpeed;
            _airPressure = weatherData.airPressure;

            // Update UI with initial weather data
            dispatcher.TryEnqueue(() =>
            {
                _performanceMetricSampler.Temperature = _temperature;
                _performanceMetricSampler.Humidity = _humidity;
                _performanceMetricSampler.WindSpeed = _windSpeed;
                _performanceMetricSampler.AirPressure = _airPressure;

                foreach (var widget in _widgetService.GetAllWidgets().OfType<Widget>())
                {
                    switch (widget.TemplateKey)
                    {
                        case "TemperatureWidget":
                            widget.Metric = _temperature;
                            widget.UpdateStringAction?.Invoke();
                            break;
                        case "HumidityWidget":
                            widget.Metric = _humidity;
                            widget.UpdateStringAction?.Invoke();
                            break;
                        case "WindSpeedWidget":
                            widget.Metric = _windSpeed;
                            widget.UpdateStringAction?.Invoke();
                            break;
                        case "AirPressureWidget":
                            widget.Metric = _airPressure;
                            widget.UpdateStringAction?.Invoke();
                            break;
                    }
                }
            });

            while (!token.IsCancellationRequested)
            {
                // Update system metrics every 500ms
                _cpuUsage = _performanceMetricSampler.CpuUsageCounter.NextValue();
                _ramUsage = _performanceMetricSampler.RamUsageCounter.NextValue();
                _storageUsage = _performanceMetricSampler.StorageUsageCounter.NextValue();
                _networkUsage = _performanceMetricSampler.NetworkUsageCounter.NextValue() * 8f / 1000f;

                // Update weather when the sampler says it's time (every 30 seconds)
                if (_performanceMetricSampler.ShouldUpdateWeather())
                {
                     weatherData = await _performanceMetricSampler.GetWeatherDataAsync("Sydney");
                    _temperature = weatherData.temperature;
                    _humidity = weatherData.humidity;
                    _windSpeed = weatherData.windSpeed;
                    _airPressure = weatherData.airPressure;
                }

                // Register the values to the widgets
                Dictionary<string, float> widgetData = new Dictionary<string, float>
                {
                    { "CpuUsageWidget", _cpuUsage },
                    { "RamUsageWidget", _ramUsage },
                    { "StorageUsageWidget", _storageUsage },
                    { "NetworkUsageWidget", _networkUsage },
                    { "TemperatureWidget", _temperature },
                    { "HumidityWidget", _humidity },
                    { "WindSpeedWidget", _windSpeed },
                    { "AirPressureWidget", _airPressure }
                };

                // Dispatch to UI thread
                dispatcher.TryEnqueue(() =>
                {
                    _performanceMetricSampler.CpuUsage = _cpuUsage;
                    _performanceMetricSampler.RamUsage = _ramUsage;
                    _performanceMetricSampler.StorageUsage = _storageUsage;
                    _performanceMetricSampler.NetworkUsage = _networkUsage;
                    _performanceMetricSampler.Temperature = _temperature;
                    _performanceMetricSampler.Humidity = _humidity;
                    _performanceMetricSampler.WindSpeed = _windSpeed;
                    _performanceMetricSampler.AirPressure = _airPressure;

                    foreach (var widget in _widgetService.GetAllWidgets().OfType<Widget>())
                    {
                        if (widgetData.ContainsKey(widget.TemplateKey))
                        {
                            widget.Metric = widgetData[widget.TemplateKey];
                            widget.UpdateStringAction?.Invoke();
                        }
                    }
                });

                await Task.Delay(500, token);
            }
        }
    }
}
