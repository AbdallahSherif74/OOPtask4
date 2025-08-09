using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPtask4
{
    internal class Complex
    {
        public int Real {  get; set; }
        public int imag { get; set; }

        public static Complex operator + (Complex left, Complex right)
        {
            Complex result = new Complex();
            result.Real = (left?.Real ?? 0)  + (right?.Real?? 0);
            result.imag = (left?.imag ?? 0)+ (right?.imag?? 0);
            return result;
        }

        public override string ToString()
        {
            return $"{Real}+{imag}i";
        }


    }
}
