using System;
using System.Collections.Generic;

namespace Task4
{
    internal class Zad4
    {
        static void Main(string[] args)
        {
            // Списъкът може да съхранява най-много три имена.
            LimitedList<string> team = new LimitedList<string>(3);
            team.Add("Ана");
            team.Add("Петър");
            team.Add("Мария");
            team.Add("Иван"); // Няма свободно място и името няма да се добави.

            Console.WriteLine($"Размер: {team.Count()}");
            Console.WriteLine($"Първи: {team.Get(0)}");
            Console.WriteLine($"Пълен: {team.IsFull()}");

            // Същият шаблонен клас може да пази и цели числа.
            LimitedList<int> scores = new LimitedList<int>(2);
            scores.Add(95);
            scores.Add(87);
            scores.Add(100); // Третото число не се добавя: капацитетът е две.
        }
    }

    // T определя типа на елементите при създаване на конкретен списък.
    class MyList<T>
    {
        // protected позволява на наследника да проверява броя на елементите.
        protected List<T> items = new List<T>();

        // virtual позволява на наследника да промени начина на добавяне.
        public virtual void Add(T item)
        {
            items.Add(item);
        }

        // Връща елемента на посочения индекс; индексите започват от 0.
        public T Get(int index)
        {
            return items[index];
        }

        // Връща текущия брой елементи, а не максималния капацитет.
        public int Count()
        {
            return items.Count;
        }
    }

    // Наследникът запазва същия тип T и добавя ограничение за броя елементи.
    class LimitedList<T> : MyList<T>
    {
        public int Capacity { get; set; }

        // Капацитетът се задава при създаване на списъка.
        public LimitedList(int capacity)
        {
            Capacity = capacity;
        }

        // Списъкът е пълен, когато броят достигне или надхвърли капацитета.
        public bool IsFull()
        {
            return items.Count >= Capacity;
        }

        // Предефинира наследения Add, за да провери дали има свободно място.
        public override void Add(T item)
        {
            if (IsFull())
            {
                Console.WriteLine($"Списъкът е пълен! {item} не е добавен.");
                return; // Прекратява метода, без да добавя елемента.
            }

            // При свободно място използваме добавянето от родителския клас.
            base.Add(item);
        }
    }
}
