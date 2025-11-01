using Lab6_Cars.Models;
using Lab6_Cars.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace Lab6_Cars_WPF.Views
{
    public partial class MainWindow : Window
    {
        private CarCatalog _catalog = new CarCatalog();
        private readonly string _filePath = "cars.json";

        public MainWindow()
        {
            InitializeComponent();
            RefreshListView(_catalog.GetAll());

           
            BtnAddCar.Click += BtnAddCar_Click;
            BtnFilter.Click += BtnFilter_Click;
            BtnRemove.Click += BtnRemove_Click;
            BtnSort.Click += BtnSort_Click;
            BtnLoad.Click += BtnLoad_Click;
            BtnSave.Click += BtnSave_Click;
        }

        private void RefreshListView(List<Car> cars)
        {
            CarsListView.ItemsSource = null;
            CarsListView.ItemsSource = cars;
        }

        private void BtnAddCar_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string brand = TxtBrand.Text.Trim();
                string owner = TxtOwner.Text.Trim();
                if (!int.TryParse(TxtYear.Text.Trim(), out int year))
                {
                    MessageBox.Show("Введіть правильний рік!");
                    return;
                }
                if (!int.TryParse(TxtMileage.Text.Trim(), out int mileage))
                {
                    MessageBox.Show("Введіть правильний пробіг!");
                    return;
                }

                Car car = new Car(brand, owner, year, mileage);
                _catalog.Add(car);
                RefreshListView(_catalog.GetAll());

                // Очистка полів
                TxtBrand.Clear();
                TxtOwner.Clear();
                TxtYear.Clear();
                TxtMileage.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void BtnFilter_Click(object sender, RoutedEventArgs e)
        {
            if (!int.TryParse(TxtFilter.Text.Trim(), out int year))
            {
                MessageBox.Show("Введіть правильний рік для фільтру!");
                return;
            }

            var filtered = _catalog.FilterByYear(year);
            RefreshListView(filtered);
        }

        private void BtnRemove_Click(object sender, RoutedEventArgs e)
        {
            if (CarsListView.SelectedItem is Car selectedCar)
            {
                _catalog.Remove(selectedCar);
                var currentList = CarsListView.ItemsSource.Cast<Car>().ToList(); 
                currentList.Remove(selectedCar);
                RefreshListView(currentList);
            }
            else
            {
                MessageBox.Show("Оберіть машину для видалення.");
            }
        }

        private void BtnSort_Click(object sender, RoutedEventArgs e)
        {
            var currentList = CarsListView.ItemsSource.Cast<Car>().ToList();

            currentList.Sort((c1, c2) => c1.Mileage.CompareTo(c2.Mileage));

            RefreshListView(currentList);
        }

        private async void BtnLoad_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var reader = new Lab6_Cars.Services.JsonFileReader<Car>();
                List<Car> loadedCars = await reader.ReadAsync(_filePath);

                foreach (var car in loadedCars)
                {
                     _catalog.Add(car);
                   
                }

                RefreshListView(_catalog.GetAll());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при завантаженні: " + ex.Message);
            }
        }
        private async void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var writer = new Lab6_Cars.Services.JsonFileWriter<Car>();
                await writer.WriteAsync(_filePath, _catalog.GetAll());
                MessageBox.Show("Дані збережено у файл " + _filePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при збереженні: " + ex.Message);
            }
        }

       
    }
}