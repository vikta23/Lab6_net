using System.Collections.Generic;
using Lab6_Cars.Models;

namespace Lab6_Cars.Comparers
{
    public class CarMileageComparer : IComparer<Car>
    {
        public int Compare(Car x, Car y)
        {
            return x.Mileage.CompareTo(y.Mileage);
        }
    }
}