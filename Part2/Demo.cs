using System;

namespace MagazineProject.Part2
{
    class Demo
    {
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
        }
    }
}
