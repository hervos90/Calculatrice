using Calculatrice.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculatrice.Operations
{
    internal class Multiplication : IOperation
    {
        public double Operation(double x, double y)
        {
            return x * y;
        }
    }
}
