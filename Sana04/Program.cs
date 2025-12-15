using System;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Sana04
{
    public class Program
    {
        private static void Main()
        {
            Console.InputEncoding = Encoding.UTF8;
            Console.OutputEncoding = Encoding.UTF8;

            MyDate start = new(2025, 12, 25, 16, 30);
            MyDate finish = new(2025, 12, 25, 18, 00);

            Airplane airplane = new Airplane("Київ", "Львів", start, finish);

            Console.WriteLine("-Рейс-");
            Console.WriteLine("Місто відправлення: " + airplane.GetStartCity());
            Console.WriteLine("Місто прибуття: " + airplane.GetFinishCity());
            Console.WriteLine("Дата та час відправлення: " + airplane.GetStartDate());
            Console.WriteLine("Дата та час прибуття: " + airplane.GetFinishDate());
            Console.WriteLine("Загальний час у дорозі: " + airplane.GetTotalTime() + " хвилин");
            Console.WriteLine("Чи прибуває в той самий день? " + (airplane.IsArrivingToday() ? "Так!\n" : "Ні.\n"));

            Currency usd = new Currency("USD", 42);
            Console.WriteLine("-Товар-");
            Console.WriteLine("Валюта: " + usd.GetName());
            Console.WriteLine("Курс до гривні: " + usd.GetExchangeRateToUAH());

            
            Product product = new Product("Phone", 500, usd, 10, "Samsung", (decimal)0.2);
            Console.WriteLine("Загальна вага: " + product.GetTotalWeight() + " кг");
            Console.WriteLine("Ціна в гривнях за одиницю: " + product.GetPriceInUAH() + " грн");
            Console.WriteLine("Загальна ціна: " + product.GetTotalPriceInUAH() + " грн");
        }
    }
}