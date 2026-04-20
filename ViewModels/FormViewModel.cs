using Auta.Commands;
using Auta.Models;
using Auta.Services;
using Auta.Stores;

namespace Auta.ViewModels
{
    public class FormViewModel : ViewModelBase
    {
        private readonly NavigationStore navigationStore;
        private readonly CarsProvider carsProvider;

        private Car _car;

        private Car carCopy;

        public string Brand
        {
            get => _car.Brand;
            set { _car.Brand = value; OnPropertyChanged(); }
        }

        public string Model
        {
            get => _car.Model;
            set { _car.Model = value; OnPropertyChanged(); }
        }

        public int ProductionYear
        {
            get => _car.ProductionYear;
            set { _car.ProductionYear = value; OnPropertyChanged(); }
        }

        public float Power
        {
            get => _car.Power;
            set { _car.Power = value; OnPropertyChanged(); }
        }

        public RelayCommand SaveCommand { get; set; }
        public RelayCommand CancelCommand { get; set; }


        public FormViewModel(NavigationStore navigationStore, CarsProvider carsProvider, Car car)
        {
            this.navigationStore = navigationStore;
            this.carsProvider = carsProvider;
            _car = car;

            carCopy = new()
            {
                Brand = car.Brand,
                Model = car.Model,
                ProductionYear = car.ProductionYear,
                Power = car.Power
            };

            SaveCommand = new(Save);
            CancelCommand = new(Cancel);
        }

        private void Save(object? obj)
        {
            navigationStore.CurrentViewModel = new HomeViewModel(navigationStore, carsProvider);
        }

        private void Cancel(object? obj)
        {
            _car.Power = carCopy.Power;
            _car.ProductionYear = carCopy.ProductionYear;
            _car.Model = carCopy.Model;
            _car.Brand = carCopy.Brand;

            navigationStore.CurrentViewModel = new HomeViewModel(navigationStore, carsProvider);
        }
    }
}
