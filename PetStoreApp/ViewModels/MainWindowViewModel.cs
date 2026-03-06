using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PetStoreApp.Models;
using System.Collections.ObjectModel;
using System.Linq;

namespace PetStoreApp.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        private readonly PetStoreDbContext _dbContext;

        [ObservableProperty]
        private ObservableCollection<Animal> _animals = new();

        [ObservableProperty]
        private string _newName = "";

        [ObservableProperty]
        private string _newSpecies = "";

        [ObservableProperty]
        private string _newPrice = "";

        [ObservableProperty]
        private Animal? _selectedAnimal;

        [RelayCommand]
        private void DeleteAnimal()
        {
            if (SelectedAnimal != null)
            {
                // Видаляємо з бази даних MySQL
                _dbContext.Animals.Remove(SelectedAnimal);
                _dbContext.SaveChanges();
                Animals.Remove(SelectedAnimal);

                SelectedAnimal = null;
            }
        }

        public MainWindowViewModel()
        {
            _dbContext = new PetStoreDbContext();

            // Цей метод автоматично створить базу даних і таблиці, якщо їх ще немає
            _dbContext.Database.EnsureCreated();

            LoadAnimals();
        }

        private void LoadAnimals()
        {
            Animals = new ObservableCollection<Animal>(_dbContext.Animals.ToList());
        }

        [RelayCommand]
        private void AddAnimal()
        {
            if (string.IsNullOrWhiteSpace(NewName) || string.IsNullOrWhiteSpace(NewSpecies))
                return;


            decimal.TryParse(NewPrice, out decimal finalPrice);

            var newAnimal = new Animal
            {
                Name = NewName,
                Species = NewSpecies,
                Price = finalPrice
            };

            // Додаємо в базу даних MySQL
            _dbContext.Animals.Add(newAnimal);
            _dbContext.SaveChanges();

            Animals.Add(newAnimal);

            NewName = "";
            NewSpecies = "";
            NewPrice = "";
        }

    }
}