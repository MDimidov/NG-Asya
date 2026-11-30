using System;

namespace Task1
{
    internal class Zad1
    {
        static void Main(string[] args)
        {

            // Box<T> приема всеки тип; тук T е int.
            Box<int> box1 = new Box<int>(5);

            // Същият клас се използва повторно с T = string.
            Box<string> box2 = new Box<string>("Advanced");


            // ToString() задава текста, който се извежда за обекта.
            Console.WriteLine(box1.ToString());
            Console.WriteLine(box2.ToString());


            // Наследникът добавя етикет към стойността от родителския Box<T>.
            LabeledBox<int> lb1 = new LabeledBox<int>("TV", 3);

            Console.WriteLine(lb1.ToString());


            // Наследникът също работи с различни типове данни.
            LabeledBox<string> lb2 = new LabeledBox<string>("Door", "value");
            Console.WriteLine(lb2.ToString());

        }
    }

    class Box<T>
    {
        // При създаване на кутията получената стойност се записва в свойството Value.
        public Box(T value)
        {
            Value = value;
        }

        // T е шаблонен параметър: int при Box<int>, string при Box<string> и т.н.
        public T Value { get; set; }

        // override променя стандартното текстово представяне на обекта.
        public override string ToString()
        {
            return $"Стойност: {Value}";
        }
    }

    class LabeledBox<T> : Box<T>
    {
        // Допълнително свойство, специфично за кутия с етикет.
        public string Label { get; set; }

        public LabeledBox(string label, T value)
            // base(value) извиква конструктора на Box<T> и задава наследеното Value.
            : base(value)
        {
            // След инициализиране на родителската част се задава етикетът.
            Label = label;
        }

        // Използва форматирането на родителя и добавя етикета отпред.
        public override string ToString()
        {
            return $"[{Label}] " + base.ToString();
        }
    }
}
