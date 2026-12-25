using System;
using System.Diagnostics;

namespace MagazineProject.Part1
{
    class ArrayTest
    {
        const int Repeats = 100;
        const int MaxElements = 1000000;

        static bool ReadSizes(out int nrow, out int ncolumn)
        {
            char[] separators = { ' ', ',', ';', ':' };

            while (true)
            {
                Console.WriteLine("Введите число строк и столбцов одной строкой.");
                Console.Write("Разделители: пробел, запятая, точка с запятой, двоеточие " +
                              "(например, 1000 1000): ");

                var input = Console.ReadLine();
                if (input == null)
                {
                    nrow = ncolumn = 0;
                    return false;
                }

                string[] parts = input.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 2
                    && int.TryParse(parts[0], out nrow)
                    && int.TryParse(parts[1], out ncolumn)
                    && nrow > 0 && ncolumn > 0
                    && (long)nrow * ncolumn <= MaxElements)
                {
                    return true;
                }

                Console.WriteLine("Ошибка: нужны два целых положительных числа, " +
                                  $"их произведение не больше {MaxElements}.");
            }
        }

        public static void CompareArrays()
        {
            int nrow, ncolumn;
            if (!ReadSizes(out nrow, out ncolumn)) return;
            int total = nrow * ncolumn;

            // Одномерный массив
            Article[] oneDim = new Article[total];
            for (int i = 0; i < total; i++)
                oneDim[i] = new Article();

            // Двумерный прямоугольный массив
            Article[,] rect = new Article[nrow, ncolumn];
            for (int i = 0; i < nrow; i++)
                for (int j = 0; j < ncolumn; j++)
                    rect[i, j] = new Article();

            Article[][] jagged = new Article[nrow][];
            for (int i = 0; i < nrow; i++)
            {
                int length = ncolumn;
                // Для пары строк сумма длин равна двум исходным строкам.
                if (ncolumn > 1 && i < nrow / 2 * 2)
                    length += i % 2 == 0 ? -1 : 1;
                jagged[i] = new Article[length];
                for (int j = 0; j < length; j++)
                    jagged[i][j] = new Article();
            }

            // Замеры: внутри только операции с элементами массивов
            Stopwatch timer = Stopwatch.StartNew();
            for (int r = 0; r < Repeats; r++)
                for (int i = 0; i < total; i++)
                    oneDim[i].Rating = 5.0;
            double oneDimTime = timer.Elapsed.TotalMilliseconds;

            timer.Restart();
            for (int r = 0; r < Repeats; r++)
                for (int i = 0; i < nrow; i++)
                    for (int j = 0; j < ncolumn; j++)
                        rect[i, j].Rating = 5.0;
            double rectTime = timer.Elapsed.TotalMilliseconds;

            timer.Restart();
            for (int r = 0; r < Repeats; r++)
                for (int i = 0; i < nrow; i++)
                    for (int j = 0; j < jagged[i].Length; j++)
                        jagged[i][j].Rating = 5.0;
            double jaggedTime = timer.Elapsed.TotalMilliseconds;

            Console.WriteLine($"\nnrow = {nrow}, ncolumn = {ncolumn}, " +
                              $"элементов: {total}, повторов: {Repeats}");
            Console.WriteLine($"Одномерный массив:              {oneDimTime:F4} мс");
            Console.WriteLine($"Двумерный прямоугольный массив: {rectTime:F4} мс");
            Console.WriteLine($"Двумерный ступенчатый массив:   {jaggedTime:F4} мс");
        }
    }
}
