using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Primer5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double a = 0.5;
            double b = 1;
            double epsilon = 0.000001;
            double x0 = 0;
            double c = 0;
            int count = 0;

            double secondProizvod = 5 / (a * a);
            if (secondProizvod * Function(a) > 0)
            {
                x0 = b;
                c = a;
            }
            else
            {
                x0 = a;
                c = b;
            }

            double result = x0;
            double previous = result;
            do
            {
                count++;
                previous = result;
                result = (previous * Function(c) - c * Function(previous)) / (Function(c) - Function(previous));
            }
            while (Math.Abs(previous - result) >= epsilon);

            Console.WriteLine($"Метод хорд. {count} итераций. Корень:");
            Console.WriteLine(Math.Round(result, 6));

            double Function(double x)
            {
                return 2 * x - 5 * Math.Log(x) - 3;
            }
        }
    }
}
