using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practic_9._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Circle CircleNormal = new Circle(30);
            CircleNormal.GetArea();

            Circle CircleStrange = new Circle(-2);
            CircleStrange.GetArea();
        }
    }
}
