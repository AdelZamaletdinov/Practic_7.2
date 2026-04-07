using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Z_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Сколько долларов вы хотите обменять?");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Сколько евро вы хотите обменять?");
            int b = Convert.ToInt32(Console.ReadLine());
            CurrencyConverter.SetRates(90, 98);
            Console.WriteLine($"Конвертация долларов в рубли: { CurrencyConverter.ConvertUsdToRub(a)}");
            Console.WriteLine($"Конвертация евро в рубли: { CurrencyConverter.ConvertEuroToRub(b)}");
        }
    }
    class CurrencyConverter
    {
        public static double UsdToRubRate;
        public static double EuroToRubRate;
        public static void SetRates(double usdRate, double euroRate)
        {
            UsdToRubRate = usdRate;
            EuroToRubRate = euroRate;
        }
        public static double ConvertUsdToRub(double usd)
        {
            return usd * UsdToRubRate;
        }
        public static double ConvertEuroToRub(double euro)
        {
            return euro * EuroToRubRate;
        }
    }
}
  