using System;
using System.Collections.Generic;
using System.Text;

namespace Poo
{
    public class Circle(double Radius) : Shape
    {
        public override double CalculateArea()
        {
           return Math.PI * (Radius * Radius);
        }
    }
}
