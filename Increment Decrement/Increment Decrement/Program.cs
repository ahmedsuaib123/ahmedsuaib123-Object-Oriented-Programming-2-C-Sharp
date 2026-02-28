using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Increment_Decrement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int i, j = 1, k;
            for (i=0;i<5;i++)
            {
                k = j++ + ++j;
                Console.Write(k + " ");
            }
        }
    }
}
