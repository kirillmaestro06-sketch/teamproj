using System;

namespace MagazineProject.Part1
{
    class Demo
    {
        public static void Run()
        {
            Console.WriteLine("=== 1. ToShortString() ===");
            Magazine magazine = new Magazine();
            Console.WriteLine(magazine.ToShortString());

            Console.WriteLine("\n=== 2. Индексатор ===");
            Console.WriteLine($"Weekly:  {magazine[Frequency.Weekly]}");
            Console.WriteLine($"Monthly: {magazine[Frequency.Monthly]}");
            Console.WriteLine($"Yearly:  {magazine[Frequency.Yearly]}");

            Console.WriteLine("\n=== 3. Свойства и ToString() ===");
            Person author = new Person("Анна", "Смирнова", new DateTime(1990, 5, 14));
            magazine.Title = "Мир технологий";
            magazine.Frequency = Frequency.Weekly;
            magazine.ReleaseDate = new DateTime(2026, 12, 21);
            magazine.Circulation = 25000;
            magazine.Articles = new[] { new Article(author, "Язык C# сегодня", 4.5) };
            Console.WriteLine(magazine);

            Console.WriteLine("\n=== 4. AddArticles() ===");
            Person secondAuthor = new Person("Пётр", "Кузнецов", new DateTime(1985, 11, 3));
            magazine.AddArticles(
                new Article(secondAuthor, "Массивы в .NET", 4.8),
                new Article(author, "Классы и объекты", 3.9));
            Console.WriteLine(magazine);
            Console.WriteLine(magazine.ToShortString());
        }
    }
}
