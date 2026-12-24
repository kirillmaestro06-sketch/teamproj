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
            author.BirthYear = 1991;
            Console.WriteLine(author);
        }
    }
}
