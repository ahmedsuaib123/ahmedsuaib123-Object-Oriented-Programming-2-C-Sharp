using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Const_Readonly
{
    
    internal class Program
    {
        
        static void Main(string[] args)
        {
            Class1 c1 = new Class1();

            c1.x = 10;
            Console.WriteLine(c1.x);

            Class1.y = 100;
            Console.WriteLine(Class1.y);


        }
    }
}
