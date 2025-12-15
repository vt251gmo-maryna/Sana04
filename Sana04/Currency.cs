using System;

namespace Sana04
{
    internal class Currency
    {
        protected string Name;
        protected decimal ExRate;
        public Currency()
        {
            Name = "UAH";
            ExRate = 1.0m;
        }
        public Currency(string name, decimal exRate)
        {
            Name = name;
            ExRate = exRate;
        }
        public Currency(Currency other)
        {
            Name = other.Name;
            ExRate = other.ExRate;
        }
        public string GetName()
        {
            return Name;
        }
        public void SetName(string name)
        {
            Name = name;
        }
        public decimal GetExchangeRateToUAH()
        {
            return ExRate;
        }
        public void SetExchangeRateToUAH(decimal exRate)
        {
            ExRate = exRate;
        }
    }
}