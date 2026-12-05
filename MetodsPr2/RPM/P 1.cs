using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RPM
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double step = 0.001;
            double a = -10;
            double b = 10;

            double xPlusStep;
            for (double x = a; x < b; x = Math.Round(x + step, 5)) 
            {
                xPlusStep = Math.Round(x + step, 5);
                if ( Calculation(x) * Calculation(xPlusStep) < 0)
                {
                    Console.WriteLine($"Корень находится между {x} и {xPlusStep}");
                }
            }

            double Calculation(double x)
            {
                return (Math.Log(x) + x - 2);
            }
        }
    }
}
