using CommunityToolkit.Mvvm.ComponentModel;
using Dotnet_Assignment_2.Database.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dotnet_Assignment_2.Alerts.Models {
    public class Alert {
        public string Name { get; set; }
        private string? _thresholdString = null;
        public string? ThresholdString { 
            get => _thresholdString; 
            set {
                if(ThresholdString != value) {
                    _thresholdString = value;
                    if(int.TryParse(value, out int parsedValue)) {
                        Threshold = parsedValue;
                    } else {
                        Threshold = null;
                    }
                }
            }
        }

        public int? Threshold { get; set; }
        public bool Enabled { get; set; }
        public float SnoozeDuration { get; set; } 
        public DateTime NextAlert { get; set; } = DateTime.MinValue;
        public string Symbol { get; set; } = "%";

        public Alert(string name, int? threshold, float snoozeDuration, bool enabled, string symbol = "%") {
            Name = name;
            Threshold = threshold;
            ThresholdString = threshold?.ToString() ?? null;
            SnoozeDuration = snoozeDuration;
            Enabled = enabled;
            Symbol = symbol;
        }

        public void Load(DbAlert alert) {
            Threshold = alert.Threshold;
            ThresholdString = alert.Threshold?.ToString() ?? null;
            Enabled = alert.Enabled;
        }
    }
}
