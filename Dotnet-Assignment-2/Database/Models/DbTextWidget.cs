using Dotnet_Assignment_2.Widgets.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dotnet_Assignment_2.Database.Models {
    public class DbTextWidget : IDbWidget {
        [Key]
        public string Name { get; set; } = "";
        public bool Enabled { get; set; } = false;
        public int? ColumnPosition { get; set; } = null;
        public int? RowPosition { get; set; } = null;
        public string Text { get; set; } = "";

        public void UpdateFromWidget(TextWidget widget) {
            Enabled = widget.Enabled;
            ColumnPosition = widget.ColumnPos;
            RowPosition = widget.RowPos;
            Text = widget.Text;
        }
    }
}
