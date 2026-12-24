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

            Person author = new Person("Анна", "Смирнова", new DateTime(1990, 5, 14));
            magazine.Title = "Мир технологий";
            magazine.Frequency = Frequency.Weekly;
            magazine.ReleaseDate = new DateTime(2026, 12, 21);
            magazine.Circulation = 25000;
            magazine.Articles = new[] { new Article(author, "Язык C# сегодня", 4.5) };
            Console.WriteLine(magazine);
        }
    }
}
