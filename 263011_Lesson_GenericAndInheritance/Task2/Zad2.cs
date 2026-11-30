using System;
using System.Collections.Generic;

namespace Task2
{
    internal class Zad2
    {
        static void Main(string[] args)
        {
            // Базовият шаблонен клас съхранява елементи от произволен тип - тук string.
            Storage<string> words = new Storage<string>();

            // Add добавя елементите във вътрешния списък.
            words.Add("Apple");
            words.Add("Orange");

            words.Print();
            Console.WriteLine($"Думи: {words.Count()}");

            // NumberStorage е наследник, специализиран за целочислени стойности.
            NumberStorage numbers = new NumberStorage();

            numbers.Add(7);
            numbers.Add(12);
            numbers.Add(4);
            numbers.Add(9);

            // Print е наследен от Storage<int>.
            numbers.Print();

            // Тези методи са добавени в наследника, защото работят само с числа.
            Console.WriteLine($"Сума: {numbers.Sum()}");
            Console.WriteLine($"Най-голямо: {numbers.Max()}");
            Console.WriteLine($"Четни: {numbers.CountEven()}");
        }

    }

    class Storage<T>
    {
        // protected: списъкът не е достъпен отвън, но е достъпен в наследниците.
        protected List<T> items = new List<T>();

        // Добавя стойност от конкретния тип T.
        public void Add(T item)
        {
            items.Add(item);
        }

        // Връща броя на всички съхранени елементи.
        public int Count()
        {
            return items.Count;
        }

        // string.Join извежда елементите, разделени със запетая.
        public void Print()
        {
            Console.WriteLine(string.Join(", ", items));
        }
    }

    class NumberStorage : Storage<int>
    {
        // Обхожда наследения списък и изчислява сумата на всички числа.
        public long Sum()
        {
            // long намалява риска от препълване при по-голяма сума.
            long sum = 0;

            // items е достъпен тук, защото е protected в Storage<T>.
            foreach (int item in items)
            {
                sum += item;
            }

            return sum;
        }

        // Намира най-големия елемент с едно обхождане.
        public int Max()
        {
            // Началната стойност гарантира коректност и при изцяло отрицателни числа.
            int max = int.MinValue;

            foreach (var item in items)
            {
                // Ако е намерено по-голямо число, то става новият максимум.
                if (item > max)
                {
                    max = item;
                }
            }

            return max;
        }

        // Преброява числата, които се делят на 2 без остатък.
        public int CountEven()
        {
            int evensCount = 0;

            foreach (var item in items)
            {
                // % връща остатъка от делението; остатък 0 означава четно число.
                if (item % 2 == 0)
                {
                    evensCount++;
                }
            }

            return evensCount;
        }
    }
}
