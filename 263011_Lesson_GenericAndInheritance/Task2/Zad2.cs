using System;
using System.Collections.Generic;

namespace Task2
{
    internal class Zad2
    {
        static void Main(string[] args)
        {
            Storage<string> words = new Storage<string>();

            words.Add("Apple");
            words.Add("Orange");

            words.Print();
            Console.WriteLine($"Думи: {words.Count()}");

            NumberStorage numbers = new NumberStorage();

            numbers.Add(7);
            numbers.Add(12);
            numbers.Add(4);
            numbers.Add(9);

            numbers.Print();

            Console.WriteLine($"Сума: {numbers.Sum()}");
            Console.WriteLine($"Най-голямо: {numbers.Max()}");
            Console.WriteLine($"Четни: {numbers.CountEven()}");
        }

    }

    class Storage<T>
    {
        protected List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public int Count()
        {
            return items.Count;
        }

        public void Print()
        {
            Console.WriteLine(string.Join(", ", items));
        }
    }

    class NumberStorage : Storage<int>
    {
        public long Sum()
        {
            long sum = 0;

            foreach (int item in items)
            {
                sum += item;
            }

            return sum;
        }

        public int Max()
        {
            int max = int.MinValue;

            foreach (var item in items)
            {
                if (item > max)
                {
                    max = item;
                }
            }

            return max;
        }

        public int CountEven()
        {
            int evensCount = 0;

            foreach (var item in items)
            {
                if (item % 2 == 0)
                {
                    evensCount++;
                }
            }

            return evensCount;
        }
    }
}
