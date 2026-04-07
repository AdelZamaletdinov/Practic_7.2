using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Z_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Product product1 = new Product("Хлеб", 50, 10);
            product1.PrintInfo();

            Product product2 = new Product("Молоко", 80, 5);
            product2.PrintInfo();

            Product product3 = new Product("Сыр", 200, 3);
            product3.PrintInfo();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine("Выберите товар:");
                Console.WriteLine("1 - Хлеб, 2 - Молоко, 3 - Сыр");
                Console.Write("Номер (1-3): ");
                string choice = Console.ReadLine();
                Console.Write("Сколько: ");
                int count = int.Parse(Console.ReadLine());
                switch (choice)
                {
                    case "1":
                        product1.Sell(count);
                        break;
                    case "2":
                        product2.Sell(count);
                        break;
                    case "3":
                        product3.Sell(count);
                        break;
                    default:
                        Console.WriteLine("Неверный выбор!");
                        break;
                }
            }
                Console.WriteLine($"Общая выручка: {Product.GetTotalRevenue()} руб.");
        }
    }
    class Product
    {
        public string Name;
        public double Price;
        public int Quantity;
        public static double totalRevenue;
        public Product(string name, double price, int quantity)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
        }
        public void Sell(int soldCount)
        {
            if (soldCount <= Quantity)
            {
                double revenue = soldCount * Price;
                totalRevenue += revenue;
                Quantity -= soldCount;
                Console.WriteLine("товар продан");
                Console.WriteLine($"текущая выручка: {revenue} руб.");
            }
            else
                Console.WriteLine("недостаточно товара");
        }
        public static double GetTotalRevenue()
        {
            return totalRevenue;
        }
        public static void ResetRevenue()
        {
            totalRevenue = 0;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Название: {Name}");
            Console.WriteLine($"Цена: {Price}");
            Console.WriteLine($"Количество: {Quantity}");
            Console.WriteLine();
        }
    }
}

