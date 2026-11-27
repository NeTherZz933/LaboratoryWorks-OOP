using System;

namespace Lab10.Library
{
    public class Goods : IInit, IComparable
    {
        protected string name;
        protected double price;
        protected static Random rnd = new Random();

        public Goods() : this("Без имени", 0) { }

        public Goods(string name, double price)
        {
            Name = name;
            Price = price;
        }

        public Goods(Goods other)
        {
            if (other == null) throw new ArgumentNullException("other");
            Name = other.Name;
            Price = other.Price;
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Имя не может быть пустым");
                name = value;
            }
        }

        public double Price
        {
            get { return price; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Цена не может быть отрицательной");
                price = value;
            }
        }

        public virtual void Show()
        {
            Console.WriteLine("Товар: {0}, цена: {1:F2}", name, price);
        }

        public void Describe()
        {
            Console.WriteLine("[Невиртуально] Просто товар с именем " + name);
        }

        public virtual void Init()
        {
            Console.Write("Название: ");
            string s = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(s))
            {
                Console.WriteLine("Ошибка: название не может быть пустым.");
                Console.Write("Название: ");
                s = Console.ReadLine();
            }
            Name = s;

            Price = ReadNonNegativeDouble("Цена: ");
        }

        public virtual void RandomInit()
        {
            string[] names = { "Хлеб", "Молоко", "Мяч", "Кукла", "Сыр", "Сливки", "Кубики" };
            Name = names[rnd.Next(names.Length)] + "_" + rnd.Next(1, 100);
            Price = Math.Round(rnd.NextDouble() * 1000, 2);
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType()) return false;
            Goods g = (Goods)obj;
            return name == g.name && Math.Abs(price - g.price) < 0.0001;
        }

        public override int GetHashCode()
        {
            return (name ?? "").GetHashCode() ^ price.GetHashCode();
        }

        public virtual int CompareTo(object obj)
        {
            if (obj == null) return 1;
            Goods g = obj as Goods;
            if (g == null) throw new ArgumentException("Объект не является Товаром");
            return price.CompareTo(g.price);
        }

        // ===== Вспомогательные методы ввода с повторным запросом =====

        protected static double ReadNonNegativeDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                double value;
                if (!double.TryParse(s, out value))
                {
                    Console.WriteLine("Ошибка: введите число (например, 70 или 12,5).");
                    continue;
                }
                if (value < 0)
                {
                    Console.WriteLine("Ошибка: значение не может быть отрицательным.");
                    continue;
                }
                return value;
            }
        }

        protected static double ReadDoubleInRange(string prompt, double min, double max)
        {
            while (true)
            {
                double value = ReadNonNegativeDouble(prompt);
                if (value < min || value > max)
                {
                    Console.WriteLine("Ошибка: значение должно быть в диапазоне " + min + ".." + max + ".");
                    continue;
                }
                return value;
            }
        }

        protected static int ReadNonNegativeInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                int value;
                if (!int.TryParse(s, out value))
                {
                    Console.WriteLine("Ошибка: введите целое число.");
                    continue;
                }
                if (value < 0)
                {
                    Console.WriteLine("Ошибка: значение не может быть отрицательным.");
                    continue;
                }
                return value;
            }
        }
    }
}