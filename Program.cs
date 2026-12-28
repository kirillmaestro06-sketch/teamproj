using System;
using System.Text;

namespace MagazineProject
{
    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Write("Выберите часть (1, 2 или Enter для обеих): ");
            string choice = Console.ReadLine();
            while (choice != null && choice != "" && choice != "1" && choice != "2")
            {
                Console.Write("Введите 1, 2 или нажмите Enter: ");
                choice = Console.ReadLine();
            }

            if (choice != "2")
            {
                Part1.Demo.Run();
                Part1.ArrayTest.CompareArrays();
            }
            if (choice != "1")
                Part2.Demo.Run();
        }
    }
}
