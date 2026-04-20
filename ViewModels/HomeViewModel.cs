using Auta.Stores;
using Auta.Commands;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using System.Windows;
using Auta.Models;
using Auta.Services;

namespace Auta.ViewModels
{
    public class HomeViewModel : ViewModelBase
    {
        private readonly NavigationStore navigationStore;
        private readonly CarsProvider carsProvider;
        private readonly CarsSaveFileService carsSaveFileService;

        public int SelectedCarIndex { get; set; }

        public ObservableCollection<Car> Cars { get; set; }

        public RelayCommand OpenFileCommand { get; set; }
        public RelayCommand SaveFileCommand { get; set; }
        public RelayCommand EditCommand { get; set; }
        public RelayCommand AddCommand { get; set; }
        public RelayCommand RemoveCommand { get; set; }

        public HomeViewModel(NavigationStore navigationStore, CarsProvider carsProvider)
        {
            this.navigationStore = navigationStore;
            this.carsProvider = carsProvider;
            carsSaveFileService = new(carsProvider);

            // If the last car in the provider is empty, remove it.
            // This can happen when the user adds a new car but then closes the form without filling in any details.
            if (carsProvider.Cars.Last().Model == string.Empty && carsProvider.Cars.Last().Brand == string.Empty)
                carsProvider.Cars.RemoveAt(carsProvider.Cars.Count - 1);

            SelectedCarIndex = -1;
            Cars = [];

            foreach (var car in carsProvider.Cars)
                Cars.Add(car);

            OpenFileCommand = new(OpenFile);
            SaveFileCommand = new(SaveFile);
            EditCommand = new(Edit);
            AddCommand = new(Add);
            RemoveCommand = new(Remove);

        }

        private async void OpenFile(object? commandArgumet)
        {
            OpenFileDialog dialog = new()
            {
                Filter = "JSON files|*.json"
            };

            bool result = dialog.ShowDialog() ?? false;

            if (result)
            {
                await carsSaveFileService.LoadAllResultsAsync(dialog.FileName);

                Cars.Clear();

                foreach (var car in carsProvider.Cars)
                    Cars.Add(car);
            }
        }

        private async void SaveFile(object? commandArgumet)
        {
            SaveFileDialog dialog = new()
            {
                Filter = "JSON files|*.json"
            };

            bool result = dialog.ShowDialog() ?? false;

            if (result)
            {
                await carsSaveFileService.SaveAllResultsAsync(dialog.FileName);
            }
        }

        private void Edit(object? commandArgumet)
        {
            if (SelectedCarIndex == -1)
                return;

            navigationStore.CurrentViewModel = new FormViewModel(navigationStore, carsProvider, Cars[SelectedCarIndex]);
        }

        private void Add(object? commandArgumet)
        {
            carsProvider.Cars.Add(new());

            navigationStore.CurrentViewModel = new FormViewModel(navigationStore, carsProvider, carsProvider.Cars.Last());
        }

        private void Remove(object? commandArgumet)
        {
            if (SelectedCarIndex == -1)
                return;

            carsProvider.Cars.RemoveAt(SelectedCarIndex);
            Cars.RemoveAt(SelectedCarIndex);

            SelectedCarIndex = -1;
        }
    }
}
