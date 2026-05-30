using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using Dotnet_Assignment_2.Alerts.Models;


namespace Dotnet_Assignment_2.Database.Models {
    public class DbAlert {
        [Key]
        public string Name { get; set; } = "";
        public int? Threshold { get; set; } = null;
        public bool Enabled { get; set; } = false;

        public void Update(Alert alert) {
            Threshold = alert.Threshold;
            Enabled = alert.Enabled;
        }
    }
}
