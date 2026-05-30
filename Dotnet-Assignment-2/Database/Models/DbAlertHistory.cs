using Dotnet_Assignment_2.Alerts.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dotnet_Assignment_2.Database.Models
{
    public class DbAlertHistory {
        public int Id { get; set; }
        public string AlertType { get; set; } = "";
        public string LogMessage { get; set; } = "";
        public string Time { get; set; } = "";

        public static DbAlertHistory Create(Alert alert, float value, DateTime time) {
            DbAlertHistory log = new() {
                AlertType = alert.Name,
                LogMessage = $"{alert.Name} reached {value}{alert.Symbol}",
                Time = time.ToString()
            };
            return log;
        }
    }
}
