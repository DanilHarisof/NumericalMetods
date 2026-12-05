using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Primer1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Выберите пример (2, 12, 22):\n1.ln(x)+x^2-8=0 \n2.cos(x)+ 2x -3 = 0 \n3.sin(x)+2x^2-5=0\n\n");
            int primerNumber = int.Parse(Console.ReadLine());

            double step = 0.001;
            double a = -10;
            double b = 10;

            double xPlusStep;
            for (double x = a; x < b; x = Math.Round(x + step, 5))
            {
                xPlusStep = Math.Round(x + step, 5);
                if (Calculation(x) * Calculation(xPlusStep) < 0)
                {
                    Console.WriteLine($"Корень находится между {x} и {xPlusStep}");
                }
            }

            double Calculation(double x)
            {
                if (primerNumber == 1) return (Math.Log(x) + x*x - 8);
                else if(primerNumber == 2) return (Math.Cos(x) + 2 * x - 3);
                else return (Math.Sin(x) + 2 * x * x - 5);
            }
        }
    }
}
