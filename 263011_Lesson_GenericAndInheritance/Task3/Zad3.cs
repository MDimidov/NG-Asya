using System;
using System.Collections.Generic;

namespace Task3
{
    internal class Zad3
    {
        static void Main(string[] args)
        {
            // Този приют приема само кучета, защото T е заместен с Dog.
            Shelter<Dog> dogs = new Shelter<Dog>();
            dogs.Admit(new Dog("Рекс"));
            dogs.Admit(new Dog("Боби"));

            // dogs.Admit(new Cat("Мими")); // Грешка: Cat не е Dog.

            // За котките създаваме отделен приют със същия шаблонен клас.
            Shelter<Cat> cats = new Shelter<Cat>();
            cats.Admit(new Cat("Мими"));

            // При успешно осиновяване животното се премахва и се връща true.
            Console.WriteLine(dogs.Adopt("Рекс"));
            Console.WriteLine(dogs.Adopt("Мими"));

            // Всеки останал обитател издава звука, определен от неговия клас.
            dogs.MakeAllSpeak();
            cats.MakeAllSpeak();
        }
    }

    class Animal
    {
        public string Name { get; set; }

        // Конструкторът задава името, общо за всички животни.
        public Animal(string name)
        {
            Name = name;
        }

        // virtual позволява на наследниците да определят свой звук.
        public virtual string Speak()
        {
            return "...";
        }
    }

    class Dog : Animal
    {
        // Името се подава към конструктора на родителския клас.
        public Dog(string name) : base(name)
        {
        }

        // override заменя стандартния звук на Animal със звук на куче.
        public override string Speak()
        {
            return "Бау!";
        }
    }

    class Cat : Animal
    {
        public Cat(string name) : base(name)
        {
        }

        // Всяка котка използва собствената версия на Speak().
        public override string Speak()
        {
            return "Мяу!";
        }
    }

    // Ограничението гарантира, че T е Animal или негов наследник.
    // Затова можем да използваме Name и Speak() за всеки елемент от типа T.
    class Shelter<T> where T : Animal
    {
        private List<T> animals = new List<T>();

        // Приема животното в списъка и съобщава името му.
        public void Admit(T animal)
        {
            animals.Add(animal);
            Console.WriteLine($"Приет: {animal.Name}");
        }

        public bool Adopt(string name)
        {
            // Търсим първото животно с подаденото име.
            T? animal = animals.Find(a => a.Name == name);
            if (animal == null)
            {
                // Няма съвпадение: списъкът остава непроменен.
                return false;
            }

            animals.Remove(animal);
            return true;
        }

        public void MakeAllSpeak()
        {
            // virtual/override избира правилния звук според реалния тип на животното.
            foreach (T animal in animals)
            {
                Console.WriteLine($"{animal.Name}: {animal.Speak()}");
            }
        }
    }
}
