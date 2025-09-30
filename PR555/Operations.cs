using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace PR555
{
    public class Operations
    {
        public double Divide(double x, double y) => y != 0 ? x / y : throw new DivideByZeroException("Деление на 0");
        public double Sqrt(double x) => x > 0 ? Math.Sqrt(x) : throw new ArgumentException("Аргумент не должен равняться 0");

    }
}
