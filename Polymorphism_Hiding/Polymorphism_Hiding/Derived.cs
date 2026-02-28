using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_Hiding
{
    internal class Derived:Base
    {
        public new void Show()
        {
            Console.WriteLine("Show Method in Derived Class");
        }
    }
}
