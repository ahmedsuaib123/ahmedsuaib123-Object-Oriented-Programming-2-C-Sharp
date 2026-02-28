using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Access_Modifier;
using Access_Modifier_1;
//using Access_Modifier_Lab_Class_1;

namespace Access_Modifier_1
{
    // Case 4: Dericved/Child class from different namespace/assembly
     class Class4 : Class1
    {
        static void Main(string[] args)
        {
            Class4 c=new Class4();
            c.Test1();
            c.Test3();
            c.Test6();
        }
    }
}
