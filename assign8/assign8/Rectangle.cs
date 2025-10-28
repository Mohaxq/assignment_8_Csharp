using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assign8
{
    internal class Rectangle : Irectangle
    {
        public double area { get; set; }
        public double Length { get; set; }
        public double width { get; set; }
        public Rectangle(double length,double width)
        {
            this.Length = length;
            this.width = width;
            area = length * width;
        }
        public void Displayinfo()
        {
            Console.WriteLine("This is rectangle shape");
            Console.WriteLine($"Length: {Length}");
            Console.WriteLine($"Width: {width}");
            Console.WriteLine($"Area: {area}");
        }
    }
}
