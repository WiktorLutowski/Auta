using Auta.Models;
using Auta.Services;
using Auta.Stores;
using Auta.ViewModels;
using Auta.Views;
using System.Collections.Generic;
using System.Windows;

namespace Auta
{
    /// <summary>
    /// Entry point for the WPF application. Initializes shared stores and the main view model
    /// and shows the main window on startup.
    /// </summary>
    public partial class App : Application
    {
        private readonly NavigationStore navigationStore;
        private readonly CarsProvider carsProvider;

        private readonly MainViewModel mainViewModel;

        public App()
        {
            navigationStore = new NavigationStore();
            carsProvider = new();

            navigationStore.CurrentViewModel = new HomeViewModel(navigationStore, carsProvider);

            mainViewModel = new(navigationStore);
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            MainWindow mainWindow = new()
            {
                DataContext = mainViewModel
            };

            mainWindow.Show();
        }
    }
}
