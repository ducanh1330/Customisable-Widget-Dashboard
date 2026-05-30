using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dotnet_Assignment_2.Database.Models {
    public class DbDashboardSettings(int columns, int rows) {
        // No real problem with hard coding ID as there will only be one dashboard
        [Key]
        public int Id { get; set; } = 1;
        public int Columns { get; set; } = columns;
        public int Rows { get; set; } = rows;
    }
}
