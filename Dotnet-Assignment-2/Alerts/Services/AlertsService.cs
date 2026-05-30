using Dotnet_Assignment_2.Alerts.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dotnet_Assignment_2.Alerts.Services {
    public class AlertsService {
        public Alert CpuAlert { get; } = new Alert("CPU Usage", null, 5, true);
        public Alert RamAlert { get; } = new Alert("RAM Usage", null, 5, false);
        public Alert StorageAlert { get; } = new Alert("Storage Usage", null, 5, false);
        public Alert NetworkAlert { get; } = new Alert("Network Usage", null, 5, false, " Mbps");
    }
}
