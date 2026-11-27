using System;
using Lab10.Library;

namespace Lab10.Demo
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Лабораторная работа 10 ===");
                Console.WriteLine("Иерархия: Товар -> Продукт -> Молочный продукт; Товар -> Игрушка");
                Console.WriteLine();
                Console.WriteLine("1. Часть 1. Иерархия классов");
                Console.WriteLine("2. Часть 2. Динамическая идентификация типов (is, as)");
                Console.WriteLine("3. Часть 3. Интерфейсы IInit, IComparable, IComparer");
                Console.WriteLine("0. Выход");
                Console.WriteLine();

                int choice = ReadInt("Выберите пункт: ");

                switch (choice)
                {
                    case 1:
                        Console.Clear();
                        DemoPart1();
                        Pause();
                        break;
                    case 2:
                        Console.Clear();
                        DemoPart2();
                        Pause();
                        break;
                    case 3:
                        Console.Clear();
                        DemoPart3();
                        Pause();
                        break;
                    case 0:
                        return;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        Pause();
                        break;
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.WriteLine("Нажмите Enter для возврата в меню...");
            Console.ReadLine();
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                int value;
                if (int.TryParse(s, out value))
                    return value;
                Console.WriteLine("Ошибка: введите целое число.");
            }
        }
        static double ReadNonNegativeDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                double value;

                if (!double.TryParse(s, out value))
                {
                    Console.WriteLine("Ошибка: введите число (например, 500 или 12,5).");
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
        static int ReadNonNegativeInt(string prompt)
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
        // ================== ЧАСТЬ 1 ==================
        static void DemoPart1()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Часть 1. Иерархия классов ===\n");
                Console.WriteLine("1. Создать объекты случайно и показать все");
                Console.WriteLine("2. Создать объект вручную (Init) и показать");
                Console.WriteLine("3. Проверить Equals");
                Console.WriteLine("4. Проверить конструктор копирования");
                Console.WriteLine("5. Виртуальный vs невиртуальный метод");
                Console.WriteLine("0. Назад");
                Console.WriteLine();

                int choice = ReadInt("Выберите пункт: ");

                switch (choice)
                {
                    case 1: DemoPart1_Random(); break;
                    case 2: DemoPart1_Manual(); break;
                    case 3: DemoPart1_Equals(); break;
                    case 4: DemoPart1_Copy(); break;
                    case 5: DemoPart1_VirtualNonVirtual(); break;
                    case 0: return;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        break;
                }

                Pause();
            }
        }

        static void DemoPart1_Random()
        {
            Goods[] items = new Goods[8];
            items[0] = new Goods(); items[0].RandomInit();
            items[1] = new Product(); items[1].RandomInit();
            items[2] = new DairyProduct(); items[2].RandomInit();
            items[3] = new Toy(); items[3].RandomInit();
            items[4] = new Goods("Книга", 500);
            items[5] = new Product("Сахар", 80, 1000);
            items[6] = new DairyProduct("Кефир", 90, 500, 2.5);
            items[7] = new Toy("Робот", 1500, 5, 12, "Пластик");

            Console.WriteLine("Объекты массива (виртуальный Show):");
            foreach (Goods g in items)
                g.Show();
        }

        static void DemoPart1_Manual()
        {
            Console.WriteLine("Какой тип создать?");
            Console.WriteLine("1 - Товар");
            Console.WriteLine("2 - Продукт");
            Console.WriteLine("3 - Молочный продукт");
            Console.WriteLine("4 - Игрушка");
            int type = ReadInt("Выбор: ");

            Goods g;
            switch (type)
            {
                case 1: g = new Goods(); break;
                case 2: g = new Product(); break;
                case 3: g = new DairyProduct(); break;
                case 4: g = new Toy(); break;
                default:
                    Console.WriteLine("Неверный выбор.");
                    return;
            }

            Console.WriteLine("\nВведите данные (при ошибке будет повторный запрос):");
            g.Init();

            Console.WriteLine("\nСозданный объект:");
            g.Show();
        }

        static void DemoPart1_Equals()
        {
            Goods baseProduct = new Product("Сахар", 80, 1000);
            Goods differentName = new Product("Соль", 80, 1000);
            Goods differentWeight = new Product("Сахар", 80, 999);
            Goods differentType = new Goods("Сахар", 80);

            Console.WriteLine("baseProduct:     "); baseProduct.Show();
            Console.WriteLine("differentName:   "); differentName.Show();
            Console.WriteLine("differentWeight: "); differentWeight.Show();
            Console.WriteLine("differentType:   "); differentType.Show();

            Console.WriteLine();
            Console.WriteLine("baseProduct.Equals(differentName):   " + baseProduct.Equals(differentName)
                              + "  (ожидается False — отличается имя)");
            Console.WriteLine("baseProduct.Equals(differentWeight): " + baseProduct.Equals(differentWeight)
                              + "  (ожидается False — отличается вес)");
            Console.WriteLine("baseProduct.Equals(differentType):   " + baseProduct.Equals(differentType)
                              + "  (ожидается False — отличается тип)");

            Goods sameProduct = new Product("Сахар", 80, 1000);
            Console.WriteLine("baseProduct.Equals(sameProduct):     " + baseProduct.Equals(sameProduct)
                              + "  (ожидается True — все поля и тип совпадают)");
        }

        static void DemoPart1_Copy()
        {
            DairyProduct original = new DairyProduct("Молоко", 70, 1000, 3.2);
            DairyProduct copy = new DairyProduct(original);

            Console.Write("Оригинал: "); original.Show();
            Console.Write("Копия:    "); copy.Show();

            copy.Price = 999;

            Console.WriteLine("\nПосле изменения цены копии:");
            Console.Write("Оригинал: "); original.Show();
            Console.Write("Копия:    "); copy.Show();
            Console.WriteLine("(цена оригинала не изменилась — это независимая копия)");
        }

        static void DemoPart1_VirtualNonVirtual()
        {
            Goods baseRef = new Toy("Кукла", 300, 3, 7, "Ткань");

            Console.WriteLine("Объект Toy через ссылку Goods:");
            Console.Write("Show()     -> "); baseRef.Show(); // виртуальный, позднее связывание
            Console.Write("Describe() -> "); baseRef.Describe(); // не виртуальный, ранее связывание

            Console.WriteLine("\nВывод:");
            Console.WriteLine("- Show() виртуальный, поэтому вызвался Toy.Show()");
            Console.WriteLine("- Describe() невиртуальный, поэтому вызвался Goods.Describe(),");
            Console.WriteLine("  хотя в Toy есть свой Describe() (перекрыт через new)");
        }
        // ================== ЧАСТЬ 2 ==================
        static void DemoPart2()
        {
            Console.WriteLine("=== Часть 2. Динамическая идентификация типов ===\n");

            Goods[] items = CreateRandomArray(15);

            Console.WriteLine("Сгенерированный массив:");
            foreach (Goods g in items) g.Show();

            // --- Запрос 1 (is): товары дороже заданной цены ---
            Console.WriteLine("\n--- Запрос 1 (is): товары дороже заданной цены ---");
            double minPrice = ReadNonNegativeDouble("Введите минимальную цену: ");

            bool found = false;
            foreach (Goods g in items)
            {
                if (g is Goods && g.Price > minPrice)
                {
                    if (!found) Console.WriteLine("Найденные товары:");
                    Console.WriteLine(" - " + g.Name + " (" + g.Price.ToString("F2") + ")");
                    found = true;
                }
            }
            if (!found)
                Console.WriteLine("Товаров нет");

            // --- Запрос 2 (as): количество игрушек для заданного возраста ---
            Console.WriteLine("\n--- Запрос 2 (as): количество игрушек для заданного возраста ---");
            int age = ReadNonNegativeInt("Введите возраст ребёнка: ");

            int toysCount = 0;
            foreach (Goods g in items)
            {
                Toy t = g as Toy;
                if (t != null && t.MinAge <= age && t.MaxAge >= age)
                    toysCount++;
            }
            if (toysCount > 0)
                Console.WriteLine("Игрушек для возраста " + age + ": " + toysCount);
            else
                Console.WriteLine("Игрушек нет");

            // --- Запрос 3 (is + приведение): средняя жирность молочных продуктов ---
            Console.WriteLine("\n--- Запрос 3 (is + приведение): средняя жирность молочных продуктов ---");
            double sumFat = 0;
            int countDairy = 0;
            foreach (Goods g in items)
            {
                if (g is DairyProduct)
                {
                    DairyProduct d = (DairyProduct)g;
                    sumFat += d.FatContent;
                    countDairy++;
                }
            }
            if (countDairy > 0)
                Console.WriteLine("Средняя жирность: " + (sumFat / countDairy).ToString("F2") + "%");
            else
                Console.WriteLine("Молочных продуктов нет");

            // --- Запрос 4 (as): суммарная стоимость продуктов ---
            Console.WriteLine("\n--- Запрос 4 (as): суммарная стоимость продуктов ---");
            double totalProducts = 0;
            int countProducts = 0;
            foreach (Goods g in items)
            {
                Product p = g as Product;
                if (p != null)
                {
                    totalProducts += p.Price;
                    countProducts++;
                }
            }
            if (countProducts > 0)
                Console.WriteLine("Суммарная стоимость продуктов: " + totalProducts.ToString("F2"));
            else
                Console.WriteLine("Продуктов нет");
        }

        // ================== ЧАСТЬ 3 ==================
        static void DemoPart3()
        {
            Console.WriteLine("=== Часть 3. Интерфейсы IInit, IComparable, IComparer ===\n");

            Console.WriteLine("--- Демонстрация IInit (ввод с клавиатуры) ---");
            Goods manual = new Toy();
            Console.WriteLine("Введите данные игрушки (IInit.Init):");
            manual.Init();
            Console.Write("Создано: "); manual.Show();

            Console.WriteLine("\n--- Массив случайных объектов ---");
            Goods[] items = CreateRandomArray(6);
            Console.WriteLine("Исходный массив:");
            foreach (Goods g in items) g.Show();

            Console.WriteLine("\n--- Сортировка по цене (IComparable) ---");
            Array.Sort(items);
            foreach (Goods g in items) g.Show();

            Console.WriteLine("\n--- Сортировка по имени (IComparer) ---");
            Array.Sort(items, new SortByName());
            foreach (Goods g in items) g.Show();
        }

        // ================== ВСПОМОГАТЕЛЬНОЕ ==================
        static Goods[] CreateRandomArray(int count)
        {
            Goods[] items = new Goods[count];
            Random r = new Random();

            for (int i = 0; i < count; i++)
            {
                Goods g;
                switch (r.Next(4))
                {
                    case 0: g = new Goods(); break;
                    case 1: g = new Product(); break;
                    case 2: g = new DairyProduct(); break;
                    default: g = new Toy(); break;
                }
                g.RandomInit();
                items[i] = g;
            }
            return items;
        }

        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                double value;
                if (double.TryParse(s, out value))
                    return value;
                Console.WriteLine("Ошибка: введите число.");
            }
        }
    }
}