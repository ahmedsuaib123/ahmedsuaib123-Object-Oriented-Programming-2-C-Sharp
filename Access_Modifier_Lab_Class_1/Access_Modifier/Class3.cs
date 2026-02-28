using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Access_Modifier
{
    // Case 3: Within the Non-Derived/Non-Child class in the same assembly/namespace
    public class Class3
    {
        static void Main(string[] args)
        {

            Class1 c=new Class1();
            c.Test1();
            c.Test4();
            c.Test6();

        }
    }
}
