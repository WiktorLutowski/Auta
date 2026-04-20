using Auta.Models;
using System.Collections.ObjectModel;

namespace Auta.Services
{
    public class CarsProvider
    {
        public ObservableCollection<Car> Cars { get; } = [];

        public CarsProvider()
        {
            Cars.Add(new Car() { Brand = "Skoda", Model = "Octavia", ProductionYear = 2015, Power = 110 });
            Cars.Add(new Car() { Brand = "BMW", Model = "E30", ProductionYear = 1992, Power = 255 });
        }
    }
}
