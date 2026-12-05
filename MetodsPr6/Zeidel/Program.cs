using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zeidel
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double epsilon = 0.0001;

            Console.Write($"Введите коэффициенты строки 1 (через пробелы): ");
            string line = Console.ReadLine();
            int size = line.Split(' ').Length - 1;
            double[,] matrix = new double[size, size + 1];

            for (int i = 0; i <= size; i++)
            {
                matrix[0, i] = double.Parse(line.Split(' ')[i]);
            }

            for (int i = 1; i < size; i++)
            {
                Console.Write($"Введите коэффициенты строки {i + 1} (через пробелы): ");
                line = Console.ReadLine();
                for (int k = 0; k < line.Split(' ').Length; k++)
                {
                    matrix[i, k] = double.Parse(line.Split(' ')[k]);
                }
            }
            Console.WriteLine();

            //преобразования
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                double delitel = matrix[i, i];
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (i == j) matrix[i, j] = 0;
                    else if (j != size) matrix[i, j] = -matrix[i, j] / delitel;
                    else matrix[i, j] = matrix[i, j] / delitel;
                }
            }


            //сходимость
            double summ = 0;
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1) - 1; j++)
                {
                    summ += matrix[i, j] * matrix[i, j];
                }
            }
            if (Math.Sqrt(summ) >= 1)
            {
                Console.WriteLine($"Метод не применим {summ}");
                return;
            }
            else
            {
                Console.WriteLine("Метод применим");
            }

            //итерации
            double[] oldResult = new double[size];
            double[] newResult = new double[size];
            for (int k = 0; k < matrix.GetLength(0); k++)
            {
                newResult[k] = matrix[k, size];
            }
            do
            {
                for (int k = 0; k < matrix.GetLength(0); k++)
                {
                    oldResult[k] = newResult[k];
                }
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    newResult[i] = matrix[i, size];
                    for (int j = 0; j < matrix.GetLength(1) - 1; j++)
                    {
                        newResult[i] += matrix[i, j] * newResult[j];
                    }
                }
            }
            while (Stop() == false);

            Console.WriteLine("Ответ:");
            for (int k = 0; k < matrix.GetLength(0); k++)
            {
                Console.WriteLine(Math.Round(oldResult[k], 4));
            }

            bool Stop()
            {
                summ = 0;
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    summ += (oldResult[i] - newResult[i]) * (oldResult[i] - newResult[i]);
                }
                return Math.Sqrt(summ) < epsilon;
            }
        }
    }
}

//22,52 -4,62 -1,41 0,53
//-5,10 -28,37 4,58 -8,78
//4,68 -1,91 23,85 5,14

//-23,98 1,50 -8,78 7,74 -0,04
//-8,70 -28,73 3,86 8,08 7,86
//1,62 3,88 -18,17 -8,68 -0,44
//-6,97 1,96 1,55 -29,54 -2,02

//-17,01 6,28 -8,25 -2,57 3,05 -6,47
//7,98 18,40 0,79 -0,35 8,54 0,28
//-8,82 2,07 -15,99 4,30 1,03 -4,39
//2,43 -4,29 0,52 31,46 4,78 5,05
//-5,82 1,84 3,11 6,42 21,47 -0,54
