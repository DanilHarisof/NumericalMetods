using System;

namespace MetodsPr7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите количество узловых точек: ");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("В какой точке вычислить значение: ");
            double x = double.Parse(Console.ReadLine());

            Console.WriteLine("Введите аргументы через пробел: ");
            double[] values = new double[n];
            string line = Console.ReadLine();
            for (int i = 0; i < n; i++)
            {
                values[i] = double.Parse(line.Split(' ')[i]);
            }

            Console.WriteLine("Введите значения функции через пробел: ");
            double[] arguments = new double[n];
            line = Console.ReadLine();
            for (int i = 0; i < n; i++)
            {
                arguments[i] = double.Parse(line.Split(' ')[i]);
            }

            double L = 0;
            for (int i = 0; i < n; i++)
            {
                double P = values[i];
                for (int j = 0; j < n; j++)
                {
                    if (i != j)
                    {
                        P *= (x - arguments[j]) / (arguments[i] - arguments[j]);
                    }
                }
                L += P;
            }

            Console.WriteLine($"\nОтвет: {L}");
        }
    }
}

//5
//1,02
//0,27 0,93 1,46 2,11 2,87
//2,60 2,43 2,06 0,25 -2,60

//5
//2,34
//0,27 0,93 1,46 2,11 2,87
//2,60 2,43 2,06 0,25 -2,60

//5
//0,65
//0,27 0,93 1,46 2,11 2,87
//2,60 2,43 2,06 0,25 -2,60

//5
//1,28
//0,27 0,93 1,46 2,11 2,87
//2,60 2,43 2,06 0,25 -2,60
