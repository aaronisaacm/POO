using System;
using System.Collections.Generic;
using System.Text;

namespace Poo
{
    public  class Square (double Side) : Shape
    {

        public override double CalculateArea()
        {
            return Side * Side;
        }
    }
}
