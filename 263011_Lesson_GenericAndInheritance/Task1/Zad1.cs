using System;

namespace Task1
{
    internal class Zad1
    {
        static void Main(string[] args)
        {

            Box<int> box1 = new Box<int>(5);

            Box<string> box2 = new Box<string>("Advanced");


            Console.WriteLine(box1.ToString());
            Console.WriteLine(box2.ToString());


            LabeledBox<int> lb1 = new LabeledBox<int>("TV", 3);

            Console.WriteLine(lb1.ToString());


            LabeledBox<string> lb2 = new LabeledBox<string>("Door", "value");
            Console.WriteLine(lb2.ToString());

        }
    }

    class Box<T>
    {
        public Box(T value)
        {
            Value = value;
        }

        public T Value { get; set; }

        public override string ToString()
        {
            return $"Стойност: {Value}";
        }
    }

    class LabeledBox<T> : Box<T>
    {
        public string Label { get; set; }

        public LabeledBox(string label, T value)
            : base(value)
        {
            Label = label;
        }

        public override string ToString()
        {
            return $"[{Label}] " + base.ToString();
        }
    }
}