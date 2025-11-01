using System.Collections.Generic;
using System.Linq;
using Lab6_Cars.Models;
using Lab6_Cars.Comparers;

namespace Lab6_Cars.Services
{
    public class CarCatalog
    {
        private List<Car> _cars = new();

        public void Add(Car car) => _cars.Add(car);
        public void Remove(Car car) => _cars.Remove(car);
        public List<Car> GetAll() => new List<Car>(_cars);
        public List<Car> FilterByYear(int year) => _cars.Where(c => c.Year < year).ToList();
        public List<Car> SortByMileage()
        {
            var sorted = new List<Car>(_cars);
            sorted.Sort(new CarMileageComparer());
            return sorted;
        }
    }
}