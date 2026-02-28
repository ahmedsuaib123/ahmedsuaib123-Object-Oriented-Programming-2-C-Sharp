using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Const_Readonly
{
    class Class1
    {
        public int x; // Instance Variable
        public static int y; // Class Variable

        static Class1()
        {
            Console.WriteLine("Static Default Constructor");
        }

        public Class1()
        {
            Console.WriteLine("Non-Static Default Constructor");
        }
    }
}
