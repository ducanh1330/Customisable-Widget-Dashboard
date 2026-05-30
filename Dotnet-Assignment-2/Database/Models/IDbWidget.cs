using Dotnet_Assignment_2.Widgets;
using Dotnet_Assignment_2.Widgets.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dotnet_Assignment_2.Database.Models {
    public interface IDbWidget {
        string Name { get; set; }
        bool Enabled { get; set; }
        int? ColumnPosition { get; set; }
        int? RowPosition { get; set; }

        public void UpdateFromWidget(IWidget widget) {

        }
    }
}
