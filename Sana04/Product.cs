using System;

namespace Sana04
{
    internal class Product
    {
        protected string Name;
        protected decimal Price;
        protected Currency Cost;
        protected int Quantity;
        protected string Producer;
        protected decimal Weight;
        public Product()
        {
            Name = "";
            Price = 0.0m;
            Cost = new Currency();
            Quantity = 0;
            Producer = "";
            Weight = 0.0m;
        }
        public Product(string name, decimal price, Currency cost, int quantity, string producer, decimal weight)
        {
            Name = name;
            Price = price;
            Cost = new Currency(cost);
            Quantity = quantity;
            Producer = producer;
            Weight = weight;
        }
        public Product(Product other)
        {
            Name = other.Name;
            Price = other.Price;
            Cost = new Currency(other.Cost);
            Quantity = other.Quantity;
            Producer = other.Producer;
            Weight = other.Weight;
        }
        public decimal GetPriceInUAH()
        {
            return Price * Cost.GetExchangeRateToUAH();
        }
        public decimal GetTotalPriceInUAH()
        {
            return GetPriceInUAH() * Quantity;
        }
        public decimal GetTotalWeight()
        {
            return Weight * Quantity;
        }

        public string GetName()
        {
            return Name;
        }
        public void SetName(string name)
        {
            Name = name;
        }
        public decimal GetPrice()
        {
            return Price;
        }
        public void SetPrice(decimal price)
        {
            Price = price;
        }
        public Currency GetCost()
        {
            return Cost;
        }
        public void SetCost(Currency cost)
        {
            Cost = new Currency(cost);
        }
        public int GetQuantity()
        {
            return Quantity;
        }
        public void SetQuantity(int quantity)
        {
            Quantity = quantity;
        }
        public string GetProducer()
        {
            return Producer;
        }
        public void SetProducer(string producer)
        {
            Producer = producer;
        }
        public decimal GetWeight()
        {
            return Weight;
        }
        public void SetWeight(decimal weight)
        {
            Weight = weight;
        }
    }
}