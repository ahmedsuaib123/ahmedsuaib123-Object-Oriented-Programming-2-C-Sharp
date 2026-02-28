using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Access_Modifier
{
    // Case 2: Within the Derived/Child class in the same assembly/namespace
    public class Class2:Class1
    {
        static void Main(string[] args)
        {
            Class2 c = new Class2();
            c.Test1();
            c.Test3();
            c.Test4();
            c.Test5();
            c.Test6();
        }
    }
}
