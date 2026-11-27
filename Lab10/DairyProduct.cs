using System;

namespace Lab10.Library
{
    public class DairyProduct : Product
    {
        protected double fatContent;

        public DairyProduct() : this("Молочный продукт", 0, 0, 0) { }

        public DairyProduct(string name, double price, double weight, double fatContent)
            : base(name, price, weight)
        {
            FatContent = fatContent;
        }

        public DairyProduct(DairyProduct other) : base(other)
        {
            FatContent = other.FatContent;
        }

        public double FatContent
        {
            get { return fatContent; }
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentException("Жирность должна быть в диапазоне 0..100");
                fatContent = value;
            }
        }

        public override void Show()
        {
            Console.WriteLine("Молочный продукт: {0}, цена: {1:F2}, вес: {2:F2} г, жирность: {3:F1}%",
                name, price, weight, fatContent);
        }

        public override void Init()
        {
            base.Init();
            FatContent = ReadDoubleInRange("Жирность (%): ", 0, 100);
        }

        public override void RandomInit()
        {
            base.RandomInit();
            FatContent = Math.Round(rnd.NextDouble() * 30, 1);
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj)) return false;
            DairyProduct d = (DairyProduct)obj;
            return Math.Abs(fatContent - d.fatContent) < 0.0001;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode() ^ fatContent.GetHashCode();
        }
    }
}