using Dotnet_Assignment_2.Widgets;
using Dotnet_Assignment_2.Widgets.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Dotnet_Assignment_2.Services {
    public interface IWidgetService {
        public ObservableCollection<IWidget> GetAllWidgets();
    }
}
