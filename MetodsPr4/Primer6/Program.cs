using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Primer6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double a = 0.5;
            double b = 1;
            double epsilon = 0.000001;
            int count = 0;
            double x0 = 0;
            double x1 = 0;
            double c = 0;

            double secondProizvod = 5 / (a * a);
            if (secondProizvod * Function(a) > 0)
            {
                x0 = b;
                x1 = a;
                c = a;
            }
            else
            {
                x0 = a;
                x1 = b;
                c = b;
            }

            double x_i_one = x0;
            double x_i_two = x1;
            double result_one;
            double result_two;
            do
            {
                count++;

                result_one = (x_i_one * Function(c) - c * Function(x_i_one)) / (Function(c) - Function(x_i_one));
                x_i_one = result_one;

                result_two = x_i_two - Function(x_i_two) / DerivativeInPoint(x_i_two);
                x_i_two = result_two;
            }
            while (Math.Abs(x_i_one - x_i_two) >= epsilon);


            Console.WriteLine($"Комбинированный метод. {count} итераций. Корень:");
            Console.WriteLine(Math.Round((x_i_one + x_i_two) / 2, 6));

            double Function(double x)
            {
                return 2 * x - 5 * Math.Log(x) - 3;
            }

            double DerivativeInPoint(double x)
            {
                return 2 - 5 / x;
            }
        }
    }
}
