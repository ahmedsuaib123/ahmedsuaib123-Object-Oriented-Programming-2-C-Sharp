using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_Hiding
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Base b=new Base();
            //b.Show();

            Derived d=new Derived();
            d.Show();

            Base b = d;
            b.Show();
        }
    }
}
