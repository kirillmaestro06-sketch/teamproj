using System;
using System.Diagnostics;

namespace MagazineProject.Part1
{
    class ArrayTest
    {
        const int Repeats = 100;

        public static void CompareArrays()
        {
            int nrow = 300;
            int ncolumn = 500;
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
