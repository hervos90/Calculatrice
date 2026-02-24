using Calculatrice.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Calculatrice.Operations
{
    internal class Puissance :IOperation
    {
        public double Operation(double x, double y)
        {
            return Math.Pow(x, y);
        }
    }
}
