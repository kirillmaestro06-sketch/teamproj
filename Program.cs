using System;
using System.Text;

namespace MagazineProject
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Person author = new Person("Анна", "Смирнова", new DateTime(1990, 5, 14));
            Article article = new Article(author, "Язык C# сегодня", 4.5);
            Console.WriteLine(article);
        }
    }
}
