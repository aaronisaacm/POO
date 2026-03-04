using System;
using System.Collections.Generic;
using System.Text;

namespace Poo
{
    public class Triangle (double Base, double Height) : Shape
    {
        public override double CalculateArea()
        {
            return Base * Height;
        }
    }
}
