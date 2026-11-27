using System;

namespace Lab10.Library
{
    public class Product : Goods
    {
        protected double weight;

        public Product() : this("Продукт", 0, 0) { }

        public Product(string name, double price, double weight)
            : base(name, price)
        {
            Weight = weight;
        }

        public Product(Product other) : base(other)
        {
            Weight = other.Weight;
        }

        public double Weight
        {
            get { return weight; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Вес не может быть отрицательным");
                weight = value;
            }
        }

        public override void Show()
        {
            Console.WriteLine("Продукт: {0}, цена: {1:F2}, вес: {2:F2} г", name, price, weight);
        }

        public override void Init()
        {
            base.Init();
            Weight = ReadNonNegativeDouble("Вес (г): ");
        }

        public override void RandomInit()
        {
            base.RandomInit();
            Weight = Math.Round(rnd.NextDouble() * 500, 2);
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj)) return false;
            Product p = (Product)obj;
            return Math.Abs(weight - p.weight) < 0.0001;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode() ^ weight.GetHashCode();
        }
    }
}