using System;

namespace Lab6_Cars.Models
{
    public class Car : IComparable<Car>
    {
        private string _brand;
        private string _owner;
        private int _year;
        private int _mileage;

        public string Brand
        {
            get { return _brand; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Марка не може бути порожньою.");
                _brand = value;
            }
        }

        public string Owner
        {
            get { return _owner; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ім'я власника не може бути порожнім.");
                _owner = value;
            }
        }

        public int Year
        {
            get { return _year; }
            set
            {
                int currentYear = DateTime.Now.Year;
                if (value < 1900 || value > currentYear)
                    throw new ArgumentException($"Рік має бути у межах 1900–{currentYear}.");
                _year = value;
            }
        }

        public int Mileage
        {
            get { return _mileage; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Пробіг не може бути від’ємним.");
                _mileage = value;
            }
        }

        public Car(string brand, string owner, int year, int mileage)
        {
            Brand = brand;
            Owner = owner;
            Year = year;
            Mileage = mileage;
        }

        public int CompareTo(Car other)
        {
            return Year.CompareTo(other.Year);
        }

        public override string ToString()
        {
            return $"{Brand} — {Owner} — {Year} — {Mileage} км";
        }
    }
}