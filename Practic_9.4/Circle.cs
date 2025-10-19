using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic_9._4
{
    internal class Circle
    {

        private double radius;

        public double Radius
        {
            get { return radius; }
            set
            {
                if (value > 0)
                {
                    radius = value;
                }
                else
                {
                    Console.WriteLine("Радиус должен быть > 0!");
                }
            }
        }

        public Circle(double CircleRadius)
        {
            Radius = CircleRadius;
        }
        public void GetArea()
        {
            Console.WriteLine($"Площадь круга: {Math.PI * (Radius * Radius)}");
        }
    }
}
