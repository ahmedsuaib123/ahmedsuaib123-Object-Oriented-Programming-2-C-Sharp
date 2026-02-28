using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_Overriding
{
    internal class Child:Parent
    {
        public override void Show()
        {
            Console.WriteLine("Show Method in Child Class");
        }
    }
}
