using System;

namespace IterationProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Метод простых итераций");

            double x0 = 2.5; 
            double x1 = Math.PI - Math.Asin(x0 / 10.0);

            double eps = 0.000001;
            int iter = 0;

            while (Math.Abs(x1 - x0) > eps && iter < 1000)
            {
                x0 = x1;
                x1 = Math.PI - Math.Asin(x0 / 10.0);
                iter++;
            }

            Console.WriteLine("Найденный корень: " + x1);
            Console.WriteLine("Количество итераций: " + iter);
            Console.ReadLine();
        }
    }
}