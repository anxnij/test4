using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PR555
{
    public class StringCalculator
    {
        public int SumDigitsInString(string str) 
        {
            int sum = 0;
            foreach (char c in str)
            {
                if (int.TryParse(c.ToString(), out int num))
                {
                    sum += num;
                }
            }
            return sum;
        }
    }


}
