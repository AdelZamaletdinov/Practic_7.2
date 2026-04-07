using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Practic_7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car1 = new Car();  
            car1.PrintInfo();

            Car car2 = new Car("Kia", "Rio", 120);
            car2.PrintInfo();

            Car car3 = new Car("BMW", "X5", 200);
            car3.PrintInfo();

            Console.WriteLine($"Общее кол-во созданных автомобилей: {Car.GetTotalCars()}");
        }
    }
    class Car
    {
        public string Brand;
        public string Model;
        public int Speed;
        public static int totalCarsCreated;
        public Car()
        {
            Brand = "Unknown";
            Model = "Unknown";
            Speed = 0;
            totalCarsCreated++;
        }
        public Car(string brand, string model, int speed)
        {
            Brand = brand;
            Model = model;
            Speed = speed;
            totalCarsCreated++;
        }
        public static int GetTotalCars()
        {
            return totalCarsCreated;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Бренд: {Brand}");
            Console.WriteLine($"Модель: {Model}");
            Console.WriteLine($"Скорость: {Speed}");
            Console.WriteLine();
        }
    }
}
