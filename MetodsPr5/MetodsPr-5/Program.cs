using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MetodsPr_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Выберите режим работы:\n1.Решение системы линейных уравнений\n2.Нахождение определителя\n3.Нахождение обратной матрицы");
            string variant = Console.ReadLine();
            Console.Clear();

            Console.Write($"Введите коэффициенты строки 1 (через пробелы): ");
            string line = Console.ReadLine();
            int size = line.Split(' ').Length - 1;
            double[,] matrix;

            switch (variant)
            {
                case ("1"):
                    matrix = new double[size, size + 1];

                    for (int i = 0; i <= size; i++)
                    {
                        matrix[0, i] = double.Parse(line.Split(' ')[i]);
                    }

                    Input();

                    for (int i = 0; i < size; i++) //итерации (этапы)
                    {
                        Iteration(i);
                    }
                    Answer();
                    break;

                case ("2"):
                    size++;
                    matrix = new double[size, size];
                    for (int i = 0; i < size; i++)
                    {
                        matrix[0, i] = double.Parse(line.Split(' ')[i]);
                    }

                    Input();
                    double opredilitel = 1;

                    for (int i = 0; i < size; i++) //итерации (этапы)
                    {
                        opredilitel *= matrix[i, i];
                        Iteration(i);
                    }
                    Console.WriteLine($"Определитель: {opredilitel}");
                    break;

                case ("3"):
                    size ++;
                    matrix = new double[size, 2 * size];
                    for (int i = 0; i < size; i++)
                    {
                        matrix[0, i] = double.Parse(line.Split(' ')[i]);
                    }

                    Input();
                    for (int j = 0; j < size; j++)
                    {
                        matrix[j, j + size] = 1;
                    }

                    for (int i = 0; i < size; i++) //итерации (этапы)
                    {
                        Iteration(i);
                    }

                    Console.WriteLine("Ответ: ");
                    for (int i = 0; i < size; i++)
                    {
                        for (int k = size; k < 2 * size; k++)
                        {
                            Console.Write($"{Math.Round(matrix[i, k], 3)} ");
                        }
                        Console.WriteLine();
                    }
                    Console.WriteLine();
                    break;
            }

            void Input()
            {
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
            }

            void Show()
            {
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    for (int k = 0; k < matrix.GetLength(1); k++)
                    {
                        Console.Write($"{Math.Round(matrix[i, k], 3)} ");
                    }
                    Console.WriteLine();
                }
                Console.WriteLine();
            }

            void Iteration(int i)
            {
                double divisor = matrix[i, i];
                for (int m = 0; m < matrix.GetLength(1); m++) //первичное деление
                {
                    matrix[i, m] = matrix[i, m] / divisor;
                }


                for (int k = 0; k < matrix.GetLength(0); k++) //преобразование к единичной матрице
                {
                    if (k == i) continue;

                    double factor = matrix[k, i];
                    for (int j = 0; j < matrix.GetLength(1); j++) //столбец
                    {
                        matrix[k, j] = matrix[k, j] - factor * matrix[i, j];
                    }
                }

                Show();
            }

            void Answer()
            {
                Show();
                Console.WriteLine("Ответ:");
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    Console.WriteLine(matrix[i, size]);
                }
            }
        }

//5,38 7,33 -0,24 -0,49 -8,41 4,27
//2,81 -4,69 -6,13 -3,05 -5,19 5,77
//7,60 4,78 8,59 0,98 6,72 3,70
//-8,44 -8,53 5,76 -8,34 4,96 5,95
//0,61 4,63 -4,04 1,72 3,61 -6,77

//-6,32 4,51 -3,84 -7,38 -6,56
//4,22 -4,13 -4,16 -1,93 6,36
//1,90 -2,56 -3,94 -1,61 -8,84
//7,29 -1,49 1,79 6,11 8,00
//-0,70 -2,39 -4,08 -6,90 1,65

//0,38 1,83 5,88 -5,62 3,33
//6,65 -7,51 -5,84 2,54 -5,38
//-1,37 -2,32 6,00 8,49 3,03
//-8,46 4,73 -1,71 7,04 -2,11
//-7,34 -1,04 -6,43 -4,91 -7,14
    }
}
