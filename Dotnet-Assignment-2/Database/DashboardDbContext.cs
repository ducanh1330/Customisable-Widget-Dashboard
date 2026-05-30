using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dotnet_Assignment_2.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Dotnet_Assignment_2.Database {
    public partial class DashboardDbContext : DbContext {
        public DbSet<DbAlert> Alerts { get; set; }
        public DbSet<DbAlertHistory> AlertHistory { get; set; }
        public DbSet<DbWidget> Widgets { get; set; }
        public DbSet<DbTextWidget> TextWidgets { get; set; }
        public DbSet<DbDashboardSettings> DashboardSettings { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {
            optionsBuilder.UseSqlite("Data Source=dashboard.db");
        }
    }
}
