using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assign8
{
    internal class Circle : Icircle
    {
        public double area { get; set; }
        public double radius { get; set; }
        public Circle(double radius)
        {
            this.radius = radius;
            area = Math.PI * radius * radius;
        }
        public void Displayinfo()
        {
            Console.WriteLine("This is circle shape");
            Console.WriteLine($"Radius: {radius}");
            Console.WriteLine($"Area: {area}");
        }

    }
}
