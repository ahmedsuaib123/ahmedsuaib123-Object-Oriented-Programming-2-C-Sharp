using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Grand_Parent
    {
        public int id1;

        public Grand_Parent() : this(100)
        {
            Console.WriteLine("Grand_Parent Default Constructor");
        }

        public Grand_Parent(int x)
        {
            Console.WriteLine("Grand_Parent Parameterized Constructor with 1 int");
        }
    }
}
