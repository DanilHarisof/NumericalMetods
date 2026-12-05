using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodsPr6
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
                Console.WriteLine("Метод не применим");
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
                        newResult[i] += matrix[i, j] * oldResult[j];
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

//-14,95 0,68 8,86 -0,76
//0,16 -15,38 0,53 -8,69
//4,71 -2,84 24,18 8,68

//-28,93 -7,61 -7,61 -7,29 7,68
//8,33 23,48 -6,01 1,42 -7,32
//8,64 8,40 -16,51 -7,74 -0,16
//0,91 6,13 -4,51 -22,76 -2,33

//24,58 -0,18 -7,14 -5,06 8,00 4,26
//6,98 13,75 1,10 7,43 -4,96 -6,73
//-7,20 1,42 26,33 4,35 0,58 -2,19
//-6,70 -5,30 -1,20 -21,02 6,55 8,45
//-6,19 -8,56 -3,08 -6,76 -13,61 -4,09

