using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using Microsoft.UI.Xaml;
using System.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Net.Http;  // Changed from System.Net
using Newtonsoft.Json;

namespace Dotnet_Assignment_2.Services
{
    public partial class PerformanceMetricSampler : ObservableObject
    {
        public PerformanceCounter CpuUsageCounter { get; }
        public PerformanceCounter RamUsageCounter { get; }
        public PerformanceCounter StorageUsageCounter { get; }
        public PerformanceCounter NetworkUsageCounter { get; }

        // Add HttpClient as static field
        private static readonly HttpClient _httpClient = new HttpClient();

        private int _weatherUpdateCounter = 0;
        private const int WEATHER_UPDATE_INTERVAL = 60;

        [ObservableProperty]
        public partial float CpuUsage { get; set; }
        [ObservableProperty]
        public partial float RamUsage { get; set; }
        [ObservableProperty]
        public partial float StorageUsage { get; set; }
        [ObservableProperty]
        public partial float NetworkUsage { get; set; }
        [ObservableProperty]
        public partial float Temperature { get; set; }
        [ObservableProperty]
        public partial float Humidity { get; set; }
        [ObservableProperty]
        public partial float WindSpeed { get; set; }
        [ObservableProperty]
        public partial float AirPressure { get; set; }

        public PerformanceMetricSampler()
        {
            // CPU Utilisation
            CpuUsageCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            CpuUsageCounter.NextValue();

            // RAM Utilisation
            RamUsageCounter = new PerformanceCounter("Memory", "% Committed Bytes In Use");
            RamUsageCounter.NextValue();

            // HDD / SDD Utilisation
            var storageDevices = new PerformanceCounterCategory("PhysicalDisk");
            foreach (var instance in storageDevices.GetInstanceNames())
            {
                StorageUsageCounter = new PerformanceCounter("PhysicalDisk", "% Disk Time", instance);
                break;
            }
            StorageUsageCounter!.NextValue();

            var networkInterfaces = new PerformanceCounterCategory("Network Interface");
            int numOfInterfaces = networkInterfaces.GetInstanceNames().Length;
            int count = 1;
            PerformanceCounter? defaultCounter = null;
            foreach (var instance in networkInterfaces.GetInstanceNames())
            {
                Debug.WriteLine($"Instance Name: {instance}");
                // Default to the last interface if none are active and theres no wifi interface
                if (count == numOfInterfaces) {
                    NetworkUsageCounter = defaultCounter ?? new PerformanceCounter("Network Interface", "Bytes Total/sec", instance);
                    break;
                }

                // Ensure the selected network interface is active
                NetworkUsageCounter = new PerformanceCounter("Network Interface", "Bytes Total/sec", instance);
                NetworkUsageCounter!.NextValue();

                // Default to wifi if no other active interfaces are found
                if (instance.Contains("WiFi") || instance.Contains("Wi-Fi")) defaultCounter = NetworkUsageCounter;
                if (NetworkUsageCounter.NextValue() > 0) break;
                count++;
            }
            NetworkUsageCounter!.NextValue();
        }

        public bool ShouldUpdateWeather()
        {
            _weatherUpdateCounter++;
            if (_weatherUpdateCounter >= WEATHER_UPDATE_INTERVAL)
            {
                _weatherUpdateCounter = 0;
                return true;
            }
            return false;
        }

        // Updated method using HttpClient with correct units=metric parameter
        public async Task<(float temperature, float humidity, float windSpeed, float airPressure)> GetWeatherDataAsync(string city)
        {
            try
            {
                string url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid=9b6ba89022798d35eb368ec7d12c7719&units=metric";

                var json = await _httpClient.GetStringAsync(url);
                dynamic obj = JsonConvert.DeserializeObject(json)!;

                float temp = (float)(double)obj.main.temp;
                float humidity = (float)(int)obj.main.humidity;
                float windSpeed = (float)(double)obj.wind.speed;
                float airPressure = (float)(int)obj.main.pressure;

                return (temp, humidity, windSpeed, airPressure);
            }
            catch
            {
                return (Temperature, Humidity, WindSpeed, AirPressure);
            }
        }
    }
}
