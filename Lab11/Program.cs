using System;
using System.Collections;
using System.Collections.Generic;
using Lab11.Library;

namespace Lab11
{
    class Program
    {
        static ArrayList _arrayList = new ArrayList();
        static Hashtable _hashtable = new Hashtable();
        static SortedList _sortedList = new SortedList();
        static Stack _stack = new Stack();
        static Queue _queue = new Queue();

        static List<Goods> _list = new List<Goods>();
        static Dictionary<string, Goods> _dictionary = new Dictionary<string, Goods>();
        static LinkedList<Goods> _linkedList = new LinkedList<Goods>();
        static SortedDictionary<string, Goods> _sortedDict = new SortedDictionary<string, Goods>();
        static Stack<Goods> _stackG = new Stack<Goods>();
        static Queue<Goods> _queueG = new Queue<Goods>();

        static Random _rnd = new Random();
        static string[] _names = { "Хлеб", "Молоко", "Сыр", "Масло", "Банан", "Яблоко", "Вишня", "Кефир" };

        // 1. ArrayList
        static void MenuArrayList()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== ArrayList ===");
                Console.WriteLine("Элементов: " + _arrayList.Count + ", Ёмкость: " + _arrayList.Capacity);
                Console.WriteLine();
                Console.WriteLine("1. Добавить элемент");
                Console.WriteLine("2. Вставить по индексу");
                Console.WriteLine("3. Удалить по индексу");
                Console.WriteLine("4. Удалить по значению");
                Console.WriteLine("5. Найти индекс элемента");
                Console.WriteLine("6. Сортировать");
                Console.WriteLine("7. Показать всё");
                Console.WriteLine("8. Очистить");
                Console.WriteLine("0. Назад");
                Console.WriteLine();

                int choice = ReadInt("Выбор: ");
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case 1:
                            _arrayList.Add(ReadGoods());
                            Console.WriteLine("Добавлено.");
                            break;
                        case 2:
                            int ins = ReadInt("Индекс для вставки (0.." + _arrayList.Count + "): ");
                            _arrayList.Insert(ins, ReadGoods());
                            Console.WriteLine("Вставлено.");
                            break;
                        case 3:
                            if (_arrayList.Count == 0) { Console.WriteLine("Список пуст."); break; }
                            int ri = ReadInt("Индекс (0.." + (_arrayList.Count - 1) + "): ");
                            _arrayList.RemoveAt(ri);
                            Console.WriteLine("Удалено.");
                            break;
                        case 4:
                            if (_arrayList.Count == 0) { Console.WriteLine("Список пуст."); break; }
                            _arrayList.Remove(ReadGoods());
                            Console.WriteLine("Операция выполнена.");
                            break;
                        case 5:
                            if (_arrayList.Count == 0) { Console.WriteLine("Список пуст."); break; }
                            int idx = _arrayList.IndexOf(ReadGoods());
                            Console.WriteLine(idx >= 0 ? "Индекс: " + idx : "Не найден.");
                            break;
                        case 6:
                            _arrayList.Sort();
                            Console.WriteLine("Отсортировано по цене.");
                            break;
                        case 7:
                            PrintAll(_arrayList);
                            break;
                        case 8:
                            _arrayList.Clear();
                            Console.WriteLine("Очищено.");
                            break;
                        case 0: return;
                        default: Console.WriteLine("Неверный выбор."); break;
                    }
                }
                catch (Exception ex) { Console.WriteLine("Ошибка: " + ex.Message); }

                Pause();
            }
        }

        // 2. Hashtable
        static void MenuHashtable()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Hashtable ===");
                Console.WriteLine("Пар: " + _hashtable.Count);
                Console.WriteLine();
                Console.WriteLine("1. Добавить пару");
                Console.WriteLine("2. Получить по ключу");
                Console.WriteLine("3. Удалить по ключу");
                Console.WriteLine("4. Проверить наличие ключа");
                Console.WriteLine("5. Показать всё");
                Console.WriteLine("6. Очистить");
                Console.WriteLine("0. Назад");
                Console.WriteLine();

                int choice = ReadInt("Выбор: ");
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case 1:
                            string k = ReadKey();
                            if (_hashtable.ContainsKey(k)) { Console.WriteLine("Ключ уже существует."); break; }
                            _hashtable[k] = ReadGoods();
                            Console.WriteLine("Добавлено.");
                            break;
                        case 2:
                            string k2 = ReadKey();
                            if (_hashtable.ContainsKey(k2)) Console.WriteLine(_hashtable[k2]);
                            else Console.WriteLine("Ключ не найден.");
                            break;
                        case 3:
                            _hashtable.Remove(ReadKey());
                            Console.WriteLine("Операция выполнена.");
                            break;
                        case 4:
                            Console.WriteLine(_hashtable.ContainsKey(ReadKey()) ? "Ключ есть." : "Ключа нет.");
                            break;
                        case 5:
                            if (_hashtable.Count == 0) { Console.WriteLine("(пусто)"); break; }
                            foreach (DictionaryEntry e in _hashtable)
                                Console.WriteLine("  " + e.Key + " -> " + e.Value);
                            break;
                        case 6:
                            _hashtable.Clear();
                            Console.WriteLine("Очищено.");
                            break;
                        case 0: return;
                        default: Console.WriteLine("Неверный выбор."); break;
                    }
                }
                catch (Exception ex) { Console.WriteLine("Ошибка: " + ex.Message); }

                Pause();
            }
        }

        // 3. SortedList
        static void MenuSortedList()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== SortedList ===");
                Console.WriteLine("Пар: " + _sortedList.Count + " (сортировано по ключу)");
                Console.WriteLine();
                Console.WriteLine("1. Добавить пару");
                Console.WriteLine("2. Получить значение по ключу");
                Console.WriteLine("3. Получить по индексу (GetByIndex)");
                Console.WriteLine("4. Получить ключ по индексу (GetKey)");
                Console.WriteLine("5. Найти индекс по ключу");
                Console.WriteLine("6. Удалить по ключу");
                Console.WriteLine("7. Показать всё");
                Console.WriteLine("8. Очистить");
                Console.WriteLine("0. Назад");
                Console.WriteLine();

                int choice = ReadInt("Выбор: ");
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case 1:
                            string k = ReadKey();
                            if (_sortedList.ContainsKey(k)) { Console.WriteLine("Ключ уже существует."); break; }
                            _sortedList[k] = ReadGoods();
                            Console.WriteLine("Добавлено.");
                            break;
                        case 2:
                            string k2 = ReadKey();
                            if (_sortedList.ContainsKey(k2)) Console.WriteLine(_sortedList[k2]);
                            else Console.WriteLine("Ключ не найден.");
                            break;
                        case 3:
                            if (_sortedList.Count == 0) { Console.WriteLine("(пусто)"); break; }
                            int i3 = ReadInt("Индекс (0.." + (_sortedList.Count - 1) + "): ");
                            Console.WriteLine("Значение: " + _sortedList.GetByIndex(i3));
                            break;
                        case 4:
                            if (_sortedList.Count == 0) { Console.WriteLine("(пусто)"); break; }
                            int i4 = ReadInt("Индекс (0.." + (_sortedList.Count - 1) + "): ");
                            Console.WriteLine("Ключ: " + _sortedList.GetKey(i4));
                            break;
                        case 5:
                            int pos = _sortedList.IndexOfKey(ReadKey());
                            Console.WriteLine(pos >= 0 ? "Индекс: " + pos : "Ключ не найден.");
                            break;
                        case 6:
                            _sortedList.Remove(ReadKey());
                            Console.WriteLine("Операция выполнена.");
                            break;
                        case 7:
                            if (_sortedList.Count == 0) { Console.WriteLine("(пусто)"); break; }
                            for (int i = 0; i < _sortedList.Count; i++)
                                Console.WriteLine("  [" + i + "] " + _sortedList.GetKey(i)
                                                  + " -> " + _sortedList.GetByIndex(i));
                            break;
                        case 8:
                            _sortedList.Clear();
                            Console.WriteLine("Очищено.");
                            break;
                        case 0: return;
                        default: Console.WriteLine("Неверный выбор."); break;
                    }
                }
                catch (Exception ex) { Console.WriteLine("Ошибка: " + ex.Message); }

                Pause();
            }
        }

        // 4. Stack
        static void MenuStack()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Stack (LIFO) ===");
                Console.WriteLine("Элементов: " + _stack.Count);
                Console.WriteLine();
                Console.WriteLine("1. Push (добавить в вершину)");
                Console.WriteLine("2. Pop (снять с вершины)");
                Console.WriteLine("3. Peek (посмотреть вершину)");
                Console.WriteLine("4. Показать всё (сверху вниз)");
                Console.WriteLine("5. Очистить");
                Console.WriteLine("0. Назад");
                Console.WriteLine();

                int choice = ReadInt("Выбор: ");
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        _stack.Push(ReadGoods());
                        Console.WriteLine("Push выполнен.");
                        break;
                    case 2:
                        if (_stack.Count == 0) Console.WriteLine("Стек пуст.");
                        else Console.WriteLine("Pop -> " + _stack.Pop());
                        break;
                    case 3:
                        if (_stack.Count == 0) Console.WriteLine("Стек пуст.");
                        else Console.WriteLine("Peek -> " + _stack.Peek());
                        break;
                    case 4:
                        if (_stack.Count == 0) { Console.WriteLine("(пусто)"); break; }
                        Console.WriteLine("Вершина -> дно:");
                        foreach (object o in _stack) Console.WriteLine("  " + o);
                        break;
                    case 5:
                        _stack.Clear();
                        Console.WriteLine("Очищено.");
                        break;
                    case 0: return;
                    default: Console.WriteLine("Неверный выбор."); break;
                }
                Pause();
            }
        }

        // 5. Queue
        static void MenuQueue()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Queue (FIFO) ===");
                Console.WriteLine("Элементов: " + _queue.Count);
                Console.WriteLine();
                Console.WriteLine("1. Enqueue (в конец)");
                Console.WriteLine("2. Dequeue (из начала)");
                Console.WriteLine("3. Peek (посмотреть начало)");
                Console.WriteLine("4. Показать всё");
                Console.WriteLine("5. Очистить");
                Console.WriteLine("0. Назад");
                Console.WriteLine();

                int choice = ReadInt("Выбор: ");
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        _queue.Enqueue(ReadGoods());
                        Console.WriteLine("Enqueue выполнен.");
                        break;
                    case 2:
                        if (_queue.Count == 0) Console.WriteLine("Очередь пуста.");
                        else Console.WriteLine("Dequeue -> " + _queue.Dequeue());
                        break;
                    case 3:
                        if (_queue.Count == 0) Console.WriteLine("Очередь пуста.");
                        else Console.WriteLine("Peek -> " + _queue.Peek());
                        break;
                    case 4:
                        if (_queue.Count == 0) { Console.WriteLine("(пусто)"); break; }
                        Console.WriteLine("Начало -> конец:");
                        foreach (object o in _queue) Console.WriteLine("  " + o);
                        break;
                    case 5:
                        _queue.Clear();
                        Console.WriteLine("Очищено.");
                        break;
                    case 0: return;
                    default: Console.WriteLine("Неверный выбор."); break;
                }
                Pause();
            }
        }

        // 6. List<T>
        static void MenuList()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== List<Goods> ===");
                Console.WriteLine("Элементов: " + _list.Count);
                Console.WriteLine();
                Console.WriteLine("1. Добавить элемент");
                Console.WriteLine("2. Вставить по индексу");
                Console.WriteLine("3. Удалить по индексу");
                Console.WriteLine("4. Удалить по значению");
                Console.WriteLine("5. Найти индекс");
                Console.WriteLine("6. Сортировать по цене");
                Console.WriteLine("7. Найти первый с ценой < X (Find)");
                Console.WriteLine("8. Найти все с ценой < X (FindAll)");
                Console.WriteLine("9. Удалить все с ценой > X (RemoveAll)");
                Console.WriteLine("10. Показать всё");
                Console.WriteLine("11. Очистить");
                Console.WriteLine("0. Назад");
                Console.WriteLine();

                int choice = ReadInt("Выбор: ");
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case 1: _list.Add(ReadGoods()); Console.WriteLine("Добавлено."); break;
                        case 2:
                            int i = ReadInt("Индекс (0.." + _list.Count + "): ");
                            _list.Insert(i, ReadGoods()); Console.WriteLine("Вставлено."); break;
                        case 3:
                            if (_list.Count == 0) { Console.WriteLine("Список пуст."); break; }
                            _list.RemoveAt(ReadInt("Индекс (0.." + (_list.Count - 1) + "): "));
                            Console.WriteLine("Удалено."); break;
                        case 4:
                            if (_list.Count == 0) { Console.WriteLine("Список пуст."); break; }
                            _list.Remove(ReadGoods()); Console.WriteLine("Операция выполнена."); break;
                        case 5:
                            if (_list.Count == 0) { Console.WriteLine("Список пуст."); break; }
                            int idx = _list.IndexOf(ReadGoods());
                            Console.WriteLine(idx >= 0 ? "Индекс: " + idx : "Не найден."); break;
                        case 6:
                            _list.Sort(); Console.WriteLine("Отсортировано."); break;
                        case 7:
                            if (_list.Count == 0) { Console.WriteLine("Список пуст."); break; }
                            double maxP1 = ReadDouble("Введите X: ");
                            Goods first = _list.Find(g => g.Price < maxP1);
                            Console.WriteLine(first != null ? "Первый: " + first : "Не найдено."); break;
                        case 8:
                            if (_list.Count == 0) { Console.WriteLine("Список пуст."); break; }
                            double maxP2 = ReadDouble("Введите X: ");
                            List<Goods> found = _list.FindAll(g => g.Price < maxP2);
                            Console.WriteLine("Найдено: " + found.Count);
                            foreach (Goods g in found) Console.WriteLine("  " + g);
                            break;
                        case 9:
                            if (_list.Count == 0) { Console.WriteLine("Список пуст."); break; }
                            double threshold = ReadDouble("Введите X (удаляем > X): ");
                            int removed = _list.RemoveAll(g => g.Price > threshold);
                            Console.WriteLine("Удалено: " + removed); break;
                        case 10: PrintAll(_list); break;
                        case 11: _list.Clear(); Console.WriteLine("Очищено."); break;
                        case 0: return;
                        default: Console.WriteLine("Неверный выбор."); break;
                    }
                }
                catch (Exception ex) { Console.WriteLine("Ошибка: " + ex.Message); }

                Pause();
            }
        }

        // 7. Dictionary<K,V>
        static void MenuDictionary()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Dictionary<string, Goods> ===");
                Console.WriteLine("Пар: " + _dictionary.Count);
                Console.WriteLine();
                Console.WriteLine("1. Добавить пару");
                Console.WriteLine("2. Получить по ключу");
                Console.WriteLine("3. Попробовать получить (TryGetValue)");
                Console.WriteLine("4. Удалить по ключу");
                Console.WriteLine("5. Проверить наличие ключа");
                Console.WriteLine("6. Показать всё");
                Console.WriteLine("7. Очистить");
                Console.WriteLine("0. Назад");
                Console.WriteLine();

                int choice = ReadInt("Выбор: ");
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case 1:
                            string k = ReadKey();
                            if (_dictionary.ContainsKey(k)) { Console.WriteLine("Ключ уже есть."); break; }
                            _dictionary[k] = ReadGoods();
                            Console.WriteLine("Добавлено."); break;
                        case 2:
                            string k2 = ReadKey();
                            if (_dictionary.ContainsKey(k2)) Console.WriteLine(_dictionary[k2]);
                            else Console.WriteLine("Ключ не найден.");
                            break;
                        case 3:
                            Goods v;
                            if (_dictionary.TryGetValue(ReadKey(), out v)) Console.WriteLine("Значение: " + v);
                            else Console.WriteLine("Ключ не найден.");
                            break;
                        case 4:
                            _dictionary.Remove(ReadKey());
                            Console.WriteLine("Операция выполнена.");
                            break;
                        case 5:
                            Console.WriteLine(_dictionary.ContainsKey(ReadKey()) ? "Есть." : "Нет.");
                            break;
                        case 6:
                            if (_dictionary.Count == 0) { Console.WriteLine("(пусто)"); break; }
                            foreach (KeyValuePair<string, Goods> p in _dictionary)
                                Console.WriteLine("  " + p.Key + " -> " + p.Value);
                            break;
                        case 7:
                            _dictionary.Clear(); Console.WriteLine("Очищено."); break;
                        case 0: return;
                        default: Console.WriteLine("Неверный выбор."); break;
                    }
                }
                catch (Exception ex) { Console.WriteLine("Ошибка: " + ex.Message); }

                Pause();
            }
        }

        // 8. LinkedList<T>
        static void MenuLinkedList()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== LinkedList<Goods> ===");
                Console.WriteLine("Элементов: " + _linkedList.Count);
                Console.WriteLine();
                Console.WriteLine("1. AddFirst ( добавить в начало)");
                Console.WriteLine("2. AddLast (добавить в конец)");
                Console.WriteLine("3. AddAfter (добавить после элемента)");
                Console.WriteLine("4. AddBefore (добавить перед элементом)");
                Console.WriteLine("5. Remove (удалить по значению)");
                Console.WriteLine("6. RemoveFirst (удалить первый элемент)");
                Console.WriteLine("7. RemoveLast (удалить последний элемент)");
                Console.WriteLine("8. Показать вперёд");
                Console.WriteLine("9. Показать назад");
                Console.WriteLine("10. Очистить");
                Console.WriteLine("0. Назад");
                Console.WriteLine();

                int choice = ReadInt("Выбор: ");
                Console.WriteLine();

                switch (choice)
                {
                    case 1: _linkedList.AddFirst(ReadGoods()); Console.WriteLine("Добавлено в начало."); break;
                    case 2: _linkedList.AddLast(ReadGoods()); Console.WriteLine("Добавлено в конец."); break;
                    case 3:
                        if (_linkedList.Count == 0) { Console.WriteLine("Список пуст."); break; }
                        Goods anchorA = ReadGoods();
                        LinkedListNode<Goods> nodeA = _linkedList.Find(anchorA);
                        if (nodeA == null) Console.WriteLine("Элемент не найден.");
                        else { _linkedList.AddAfter(nodeA, ReadGoods()); Console.WriteLine("Добавлено."); }
                        break;
                    case 4:
                        if (_linkedList.Count == 0) { Console.WriteLine("Список пуст."); break; }
                        Goods anchorB = ReadGoods();
                        LinkedListNode<Goods> nodeB = _linkedList.Find(anchorB);
                        if (nodeB == null) Console.WriteLine("Элемент не найден.");
                        else { _linkedList.AddBefore(nodeB, ReadGoods()); Console.WriteLine("Добавлено."); }
                        break;
                    case 5:
                        if (_linkedList.Count == 0) { Console.WriteLine("Список пуст."); break; }
                        _linkedList.Remove(ReadGoods()); Console.WriteLine("Операция выполнена."); break;
                    case 6:
                        if (_linkedList.Count == 0) Console.WriteLine("Список пуст.");
                        else { _linkedList.RemoveFirst(); Console.WriteLine("Удалён первый."); }
                        break;
                    case 7:
                        if (_linkedList.Count == 0) Console.WriteLine("Список пуст.");
                        else { _linkedList.RemoveLast(); Console.WriteLine("Удалён последний."); }
                        break;
                    case 8:
                        if (_linkedList.Count == 0) { Console.WriteLine("(пусто)"); break; }
                        foreach (Goods g in _linkedList) Console.WriteLine("  " + g);
                        break;
                    case 9:
                        if (_linkedList.Count == 0) { Console.WriteLine("(пусто)"); break; }
                        LinkedListNode<Goods> n = _linkedList.Last;
                        while (n != null) { Console.WriteLine("  " + n.Value); n = n.Previous; }
                        break;
                    case 10: _linkedList.Clear(); Console.WriteLine("Очищено."); break;
                    case 0: return;
                    default: Console.WriteLine("Неверный выбор."); break;
                }
                Pause();
            }
        }

        // 9. SortedDictionary<K,V>
        static void MenuSortedDict()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== SortedDictionary<string, Goods> ===");
                Console.WriteLine("Пар: " + _sortedDict.Count + " (сортировано по ключу)");
                Console.WriteLine();
                Console.WriteLine("1. Добавить пару");
                Console.WriteLine("2. Получить по ключу");
                Console.WriteLine("3. Удалить по ключу");
                Console.WriteLine("4. Показать всё (в алфавитном порядке)");
                Console.WriteLine("5. Очистить");
                Console.WriteLine("0. Назад");
                Console.WriteLine();

                int choice = ReadInt("Выбор: ");
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case 1:
                            string k = ReadKey();
                            if (_sortedDict.ContainsKey(k)) { Console.WriteLine("Ключ уже есть."); break; }
                            _sortedDict[k] = ReadGoods();
                            Console.WriteLine("Добавлено."); break;
                        case 2:
                            string k2 = ReadKey();
                            if (_sortedDict.ContainsKey(k2)) Console.WriteLine(_sortedDict[k2]);
                            else Console.WriteLine("Ключ не найден.");
                            break;
                        case 3:
                            _sortedDict.Remove(ReadKey());
                            Console.WriteLine("Операция выполнена.");
                            break;
                        case 4:
                            if (_sortedDict.Count == 0) { Console.WriteLine("(пусто)"); break; }
                            foreach (KeyValuePair<string, Goods> p in _sortedDict)
                                Console.WriteLine("  " + p.Key + " -> " + p.Value);
                            break;
                        case 5: _sortedDict.Clear(); Console.WriteLine("Очищено."); break;
                        case 0: return;
                        default: Console.WriteLine("Неверный выбор."); break;
                    }
                }
                catch (Exception ex) { Console.WriteLine("Ошибка: " + ex.Message); }

                Pause();
            }
        }

        // 10. Stack<T> и Queue<T>
        static void MenuGenericStackQueue()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Stack<T> и Queue<T> ===");
                Console.WriteLine("Stack<Goods>: " + _stackG.Count + " элементов");
                Console.WriteLine("Queue<Goods>: " + _queueG.Count + " элементов");
                Console.WriteLine();
                Console.WriteLine("1. Stack.Push");
                Console.WriteLine("2. Stack.Pop");
                Console.WriteLine("3. Stack.Peek");
                Console.WriteLine("4. Показать Stack");
                Console.WriteLine("5. Queue.Enqueue");
                Console.WriteLine("6. Queue.Dequeue");
                Console.WriteLine("7. Queue.Peek");
                Console.WriteLine("8. Показать Queue");
                Console.WriteLine("9. Очистить обе");
                Console.WriteLine("0. Назад");
                Console.WriteLine();

                int choice = ReadInt("Выбор: ");
                Console.WriteLine();

                switch (choice)
                {
                    case 1: _stackG.Push(ReadGoods()); Console.WriteLine("Push выполнен."); break;
                    case 2:
                        if (_stackG.Count == 0) Console.WriteLine("Stack пуст.");
                        else Console.WriteLine("Pop -> " + _stackG.Pop());
                        break;
                    case 3:
                        if (_stackG.Count == 0) Console.WriteLine("Stack пуст.");
                        else Console.WriteLine("Peek -> " + _stackG.Peek());
                        break;
                    case 4:
                        if (_stackG.Count == 0) { Console.WriteLine("(пусто)"); break; }
                        foreach (Goods g in _stackG) Console.WriteLine("  " + g);
                        break;
                    case 5: _queueG.Enqueue(ReadGoods()); Console.WriteLine("Enqueue выполнен."); break;
                    case 6:
                        if (_queueG.Count == 0) Console.WriteLine("Queue пуста.");
                        else Console.WriteLine("Dequeue -> " + _queueG.Dequeue());
                        break;
                    case 7:
                        if (_queueG.Count == 0) Console.WriteLine("Queue пуста.");
                        else Console.WriteLine("Peek -> " + _queueG.Peek());
                        break;
                    case 8:
                        if (_queueG.Count == 0) { Console.WriteLine("(пусто)"); break; }
                        foreach (Goods g in _queueG) Console.WriteLine("  " + g);
                        break;
                    case 9:
                        _stackG.Clear(); _queueG.Clear();
                        Console.WriteLine("Очищено."); break;
                    case 0: return;
                    default: Console.WriteLine("Неверный выбор."); break;
                }
                Pause();
            }
        }

        // 11. Демонстрация упаковки (пользователь задаёт N)
        static void DemoBoxing()
        {
            Console.Clear();
            Console.WriteLine("=== Сравнение ArrayList vs List<int> ===");
            Console.WriteLine("Одинаковая операция: добавить N int и просуммировать.\n");

            int n = ReadInt("Введите N (рекомендуется 100000..1000000): ");
            if (n <= 0) { Console.WriteLine("N должно быть > 0."); Pause(); return; }

            DateTime t1 = DateTime.Now;
            ArrayList arr = new ArrayList();
            for (int i = 0; i < n; i++) arr.Add(i);
            long s1 = 0;
            for (int i = 0; i < arr.Count; i++) s1 += (int)arr[i];
            DateTime t2 = DateTime.Now;

            List<int> list = new List<int>();
            for (int i = 0; i < n; i++) list.Add(i);
            long s2 = 0;
            for (int i = 0; i < list.Count; i++) s2 += list[i];
            DateTime t3 = DateTime.Now;

            Console.WriteLine();
            Console.WriteLine("ArrayList: " + n + " эл., время = " + (t2 - t1).TotalMilliseconds.ToString("F1") + " мс, сумма = " + s1);
            Console.WriteLine("List<int>: " + n + " эл., время = " + (t3 - t2).TotalMilliseconds.ToString("F1") + " мс, сумма = " + s2);
            Console.WriteLine();
            Console.WriteLine("Разница — из-за упаковки int -> object в ArrayList.");
            Pause();
        }

        static Goods ReadGoods()
        {
            Console.Write("Название (Enter — случайное): ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                name = _names[_rnd.Next(_names.Length)] + "_" + _rnd.Next(1, 100);
                double price = Math.Round(_rnd.NextDouble() * 1000, 2);
                Goods g = new Goods(name, price);
                Console.WriteLine("Сгенерировано: " + g);
                return g;
            }

            double p = ReadNonNegativeDouble("Цена: ");
            return new Goods(name, p);
        }

        static string ReadKey()
        {
            Console.Write("Ключ (строка): ");
            string s = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(s))
            {
                Console.WriteLine("Ключ не может быть пустым.");
                Console.Write("Ключ (строка): ");
                s = Console.ReadLine();
            }
            return s;
        }

        static void PrintAll(IEnumerable coll)
        {
            bool empty = true;
            foreach (object o in coll) { empty = false; Console.WriteLine("  " + o); }
            if (empty) Console.WriteLine("(пусто)");
        }

        static void PrintAll<T>(IEnumerable<T> coll)
        {
            bool empty = true;
            foreach (T item in coll) { empty = false; Console.WriteLine("  " + item); }
            if (empty) Console.WriteLine("(пусто)");
        }

        static void Pause()
        {
            Console.WriteLine();
            Console.Write("Нажмите Enter...");
            Console.ReadLine();
        }

        static int ReadInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                int v;
                if (int.TryParse(s, out v)) return v;
                Console.WriteLine("Ошибка: введите целое число.");
            }
        }

        static double ReadDouble(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string s = Console.ReadLine();
                double v;
                if (double.TryParse(s, out v)) return v;
                Console.WriteLine("Ошибка: введите число.");
            }
        }

        static double ReadNonNegativeDouble(string prompt)
        {
            while (true)
            {
                double v = ReadDouble(prompt);
                if (v < 0) { Console.WriteLine("Значение не может быть отрицательным."); continue; }
                return v;
            }
        }

        static void Main()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Лабораторная работа 11. Коллекции ===");
                Console.WriteLine();
                Console.WriteLine("Необобщённые коллекции (System.Collections):");
                Console.WriteLine("  1. ArrayList");
                Console.WriteLine("  2. Hashtable");
                Console.WriteLine("  3. SortedList");
                Console.WriteLine("  4. Stack (LIFO)");
                Console.WriteLine("  5. Queue (FIFO)");
                Console.WriteLine();
                Console.WriteLine("Обобщённые коллекции (System.Collections.Generic):");
                Console.WriteLine("  6. List<T>");
                Console.WriteLine("  7. Dictionary<K,V>");
                Console.WriteLine("  8. LinkedList<T>");
                Console.WriteLine("  9. SortedDictionary<K,V>");
                Console.WriteLine(" 10. Stack<T> и Queue<T>");
                Console.WriteLine();
                Console.WriteLine(" 11. Сравнение ArrayList vs List<T>");
                Console.WriteLine("  0. Выход");
                Console.WriteLine();

                int choice = ReadInt("Выберите пункт: ");
                Console.Clear();

                switch (choice)
                {
                    case 1: MenuArrayList(); break;
                    case 2: MenuHashtable(); break;
                    case 3: MenuSortedList(); break;
                    case 4: MenuStack(); break;
                    case 5: MenuQueue(); break;
                    case 6: MenuList(); break;
                    case 7: MenuDictionary(); break;
                    case 8: MenuLinkedList(); break;
                    case 9: MenuSortedDict(); break;
                    case 10: MenuGenericStackQueue(); break;
                    case 11: DemoBoxing(); break;
                    case 0: return;
                    default:
                        Console.WriteLine("Неверный выбор.");
                        Pause();
                        break;
                }
            }
        }
    }
}