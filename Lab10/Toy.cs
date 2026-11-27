using System;

namespace Lab10.Library
{
    public class Toy : Goods
    {
        protected int minAge;
        protected int maxAge;
        protected string material;

        public Toy() : this("Игрушка", 0, 0, 0, "Пластик") { }

        public Toy(string name, double price, int minAge, int maxAge, string material)
            : base(name, price)
        {
            MinAge = minAge;
            MaxAge = maxAge;
            Material = material;
        }

        public Toy(Toy other) : base(other)
        {
            MinAge = other.MinAge;
            MaxAge = other.MaxAge;
            Material = other.Material;
        }

        public int MinAge
        {
            get { return minAge; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Минимальный возраст не может быть отрицательным");
                minAge = value;
            }
        }

        public int MaxAge
        {
            get { return maxAge; }
            set
            {
                if (value < minAge)
                    throw new ArgumentException("Максимальный возраст не может быть меньше минимального");
                maxAge = value;
            }
        }

        public string Material
        {
            get { return material; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Материал не может быть пустым");
                material = value;
            }
        }

        public override void Show()
        {
            Console.WriteLine("Игрушка: {0}, цена: {1:F2}, возраст: {2}-{3}, материал: {4}",
                name, price, minAge, maxAge, material);
        }

        // Перекрываем НЕвиртуальный метод базового класса с помощью new
        public new void Describe()
        {
            Console.WriteLine("[Невиртуально] Игрушка: " + name + ", материал: " + material);
        }

        public override void Init()
        {
            base.Init();

            MinAge = ReadNonNegativeInt("Мин. возраст: ");

            while (true)
            {
                int maxAge = ReadNonNegativeInt("Макс. возраст: ");
                if (maxAge < MinAge)
                {
                    Console.WriteLine("Ошибка: максимальный возраст не может быть меньше минимального (" + MinAge + ").");
                    continue;
                }
                MaxAge = maxAge;
                break;
            }

            Console.Write("Материал: ");
            string m = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(m))
            {
                Console.WriteLine("Ошибка: материал не может быть пустым.");
                Console.Write("Материал: ");
                m = Console.ReadLine();
            }
            Material = m;
        }

        public override void RandomInit()
        {
            base.RandomInit();
            MinAge = rnd.Next(0, 6);
            MaxAge = MinAge + rnd.Next(1, 10);
            string[] materials = { "Пластик", "Дерево", "Металл", "Ткань" };
            Material = materials[rnd.Next(materials.Length)];
        }

        public override bool Equals(object obj)
        {
            if (!base.Equals(obj)) return false;
            Toy t = (Toy)obj;
            return minAge == t.minAge && maxAge == t.maxAge && material == t.material;
        }

        public override int GetHashCode()
        {
            return base.GetHashCode()
                   ^ minAge.GetHashCode()
                   ^ maxAge.GetHashCode()
                   ^ (material ?? "").GetHashCode();
        }
    }
}