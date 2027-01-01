using System;
using System.Collections;

namespace MagazineProject.Part2
{
    class Demo
    {
        static void Print(string header, IEnumerable items)
        {
            Console.WriteLine($"\n=== {header} ===");
            foreach (object item in items) Console.WriteLine(item);
        }

        public static void Run()
        {
            var date = new DateTime(2026, 12, 1);

            Console.WriteLine("=== 1. Сравнение объектов Edition ===");
            var e1 = new Edition("Наука", date, 1000);
            var e2 = new Edition("Наука", date, 1000);
            Console.WriteLine($"Ссылки равны: {ReferenceEquals(e1, e2)}");
            Console.WriteLine($"Объекты равны: {e1 == e2}");
            Console.WriteLine($"Хэш-коды: {e1.GetHashCode()}, {e2.GetHashCode()}");

            Console.WriteLine("\n=== 2. Некорректный тираж ===");
            try { e1.Circulation = -5; }
            catch (ArgumentException ex) { Console.WriteLine(ex.Message); }

            Console.WriteLine("\n=== 3. Объект Magazine ===");
            var petrov = new Person("Пётр", "Петров", new DateTime(1985, 3, 12));
            var smirnov = new Person("Олег", "Смирнов", new DateTime(1979, 7, 5));
            var kozlova = new Person("Мария", "Козлова", new DateTime(1992, 11, 23));
            var volkov = new Person("Антон", "Волков", new DateTime(1998, 2, 17));

            var magazine = new Magazine("Программист", Frequency.Monthly, date, 5000);
            magazine.AddEditors(petrov, smirnov);
            magazine.AddArticles(
                new Article(petrov, "Новое в C#", 4.8),
                new Article(kozlova, "Коллекции в C#", 4.2),
                new Article(volkov, "Квантовые компьютеры", 3.6));
            Console.WriteLine(magazine);
            Console.WriteLine(magazine.ToShortString());

            Console.WriteLine("\n=== 4. Свойство Edition ===");
            Console.WriteLine(magazine.Edition);

            Console.WriteLine("\n=== 5. DeepCopy ===");
            var copy = (Magazine)magazine.DeepCopy();
            magazine.Title = "Разработчик";
            magazine.Circulation = 7000;
            petrov.Surname = "Сидоров";
            ((Article)magazine.Articles[1]).Rating = 5.0;
            magazine.AddArticles(new Article(kozlova, "Паттерны проектирования", 4.5));
            Console.WriteLine("Копия:\n" + copy);
            Console.WriteLine("Изменённый оригинал:\n" + magazine);

            Print("6. Статьи с рейтингом выше 4", magazine.ArticlesWithRatingAbove(4));
            Print("7. Статьи со строкой \"C#\" в названии", magazine.ArticlesWithTitle("C#"));
        }
    }
}
