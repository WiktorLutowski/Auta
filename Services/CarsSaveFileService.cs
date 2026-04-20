using Auta.Models;
using System.IO;
using System.Text.Json;

namespace Auta.Services
{
    public class CarsSaveFileService
    {
        private readonly CarsProvider carsProvider;

        public CarsSaveFileService(CarsProvider carsProvider)
        {
            this.carsProvider = carsProvider;
        }

        public async Task LoadAllResultsAsync(string filePath)
        {
            using FileStream fileStream = new(filePath, FileMode.Open, FileAccess.Read);

            // If the file is empty, return to avoid deserialization errors
            if (fileStream.Length == 0) return;

            carsProvider.Cars.Clear();

            var cars = await JsonSerializer.DeserializeAsync<List<Car>>(fileStream) ?? [];

            foreach (var car in cars)
                carsProvider.Cars.Add(car);
        }

        public async Task SaveAllResultsAsync(string filePath)
        {
            using FileStream fileStream = new(filePath, FileMode.Create, FileAccess.Write);

            await JsonSerializer.SerializeAsync(fileStream, carsProvider.Cars);
        }
    }

}
