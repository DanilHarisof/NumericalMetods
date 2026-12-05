using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Newton
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите количество интервалов n: ");
            int n = int.Parse(Console.ReadLine());
            int pointsCount = n + 1;

            double[] arguments = new double[pointsCount];
            double[,] d = new double[pointsCount, pointsCount];
            double[] a = new double[pointsCount];

            Console.WriteLine("Введите аргументы через пробел:");
            string line = Console.ReadLine();
            for (int i = 0; i < pointsCount; i++)
            {
                arguments[i] = double.Parse(line.Split(' ')[i]);
            }

            Console.WriteLine("Введите значения функции через пробел:");
            line = Console.ReadLine();
            for (int i = 0; i < pointsCount; i++)
            {
                d[0, i] = double.Parse(line.Split(' ')[i]);
            }

            for (int i = 1; i <= n; i++)
            {
                for (int j = 0; j <= n - i; j++)
                {
                    d[i, j] = d[i - 1, j + 1] - d[i - 1, j];
                }
            }

            a[0] = d[0, 0];
            for (int i = 1; i <= n; i++)
            {
                a[i] = d[i, 0];
                for (int j = 1; j <= i; j++)
                {
                    a[i] = a[i] / j; 
                }
            }

            Console.Write("\nВведите значение x для вычисления: ");
            double x = double.Parse(Console.ReadLine());

            double h = arguments[1] - arguments[0];
            double t = (x - arguments[0]) / h;
            double P = a[0];

            for (int i = 1; i <= n; i++)
            {
                double L = a[i];
                for (int j = 1; j <= i; j++)
                {
                    L = L * (t - j + 1);
                }
                P = P + L;
            }

            Console.WriteLine($"\nЗначение функции в точке {x} = {P}");
        }
    }
}

//6
//1,05 1,06 1,07 1,08 1,09 1,10 1,11
//0,04879 0,058269 0,067659 0,076961 0,086178 0,09531 0,10436
//1,065


//6
//1,05 1,06 1,07 1,08 1,09 1,10 1,11
//0,04879 0,058269 0,067659 0,076961 0,086178 0,09531 0,10436
//1,083