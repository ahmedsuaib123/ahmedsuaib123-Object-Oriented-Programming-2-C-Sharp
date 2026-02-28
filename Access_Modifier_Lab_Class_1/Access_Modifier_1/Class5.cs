using Access_Modifier;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Access_Modifier;
using Access_Modifier_1;

namespace Access_Modifier_1
{
    // Case 5: Non-Derived/Non-Child Class from different Assembly/Namespace
    internal class Class5
    {
        static void Main(string[] args)
        {
            Access_Modifier.Class1 c = new Access_Modifier.Class1();
            c.Test1();
        }
       
    }
}
