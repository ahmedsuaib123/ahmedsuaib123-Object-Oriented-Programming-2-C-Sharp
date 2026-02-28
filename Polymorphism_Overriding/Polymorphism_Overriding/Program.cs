using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_Overriding
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Parent p=new Parent();
            p.Show();

            Child c=new Child();
            c.Show();
        }
    }
}
