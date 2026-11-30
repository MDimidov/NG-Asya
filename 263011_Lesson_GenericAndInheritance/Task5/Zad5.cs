using System;
using System.Collections.Generic;

namespace Task5
{
    internal class Zad5
    {
        static void Main(string[] args)
        {
            // Хранилището е специализирано за продукти.
            ProductRepository repo = new ProductRepository();
            repo.Add(new Product(1, "Мишка", 25.90));
            repo.Add(new Product(2, "Клавиатура", 49.50));
            repo.Add(new Product(3, "Монитор", 189.00));
            repo.Add(new Product(2, "Слушалки", 35.00)); // Повтарящото се Id се отказва.

            repo.PrintAll();
            Console.WriteLine($"Общо: {repo.TotalPrice():F2} лв");
            Console.WriteLine($"Най-скъп: {repo.MostExpensive()}");

            // FindById връща null, когато няма продукт с търсения номер.
            Product? product = repo.FindById(7);
            if (product == null)
            {
                Console.WriteLine("Продукт #7 не е намерен.");
            }
        }
    }

    // Базов клас за елементите, които имат идентификатор и име.
    class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Item(int id, string name)
        {
            Id = id;
            Name = name;
        }

        // Задава общото текстово представяне на елемента.
        public override string ToString()
        {
            return $"#{Id} {Name}";
        }
    }

    // Продуктът наследява Id и Name и добавя цена.
    class Product : Item
    {
        public double Price { get; set; }

        // base(id, name) инициализира наследените свойства чрез конструктора на Item.
        public Product(int id, string name, double price) : base(id, name)
        {
            Price = price;
        }

        public override string ToString()
        {
            // Използваме текста на родителя и добавяме цена с два знака след десетичния разделител.
            return $"{base.ToString()} - {Price:F2} лв";
        }
    }

    // Ограничението гарантира, че всеки T има свойствата на Item, включително Id.
    class Repository<T> where T : Item
    {
        // protected дава достъп до списъка и в наследниците на хранилището.
        protected List<T> items = new List<T>();

        public void Add(T item)
        {
            // Не допускаме два елемента с еднакъв идентификатор.
            if (FindById(item.Id) != null)
            {
                Console.WriteLine($"Вече има елемент с Id {item.Id}");
                return;
            }

            items.Add(item);
        }

        // T? показва, че при неуспешно търсене резултатът може да е null.
        public T? FindById(int id)
        {
            foreach (T item in items)
            {
                if (item.Id == id)
                {
                    return item;
                }
            }

            return null;
        }

        public void PrintAll()
        {
            // Console.WriteLine използва ToString() на конкретния обект.
            foreach (T item in items)
            {
                Console.WriteLine(item);
            }
        }
    }

    // Тук шаблонният параметър е фиксиран: хранилището съдържа Product.
    class ProductRepository : Repository<Product>
    {
        public double TotalPrice()
        {
            double total = 0;
            foreach (Product product in items)
            {
                total += product.Price;
            }

            return total;
        }

        public Product? MostExpensive()
        {
            // При празен списък няма най-скъп продукт и остава null.
            Product? mostExpensive = null;
            foreach (Product product in items)
            {
                // Първият продукт става текущ максимум; след това го заменя само по-скъп.
                if (mostExpensive == null || product.Price > mostExpensive.Price)
                {
                    mostExpensive = product;
                }
            }

            return mostExpensive;
        }
    }
}
