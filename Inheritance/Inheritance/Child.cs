using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Child:Parent
    {
        public int id3;

        public Child() : this(100)
        {
            Console.WriteLine("Child Default Constructor");
        }

        public Child(int x) : this(10, 20)
        {
            Console.WriteLine("Child Parameterized Constructor with 1 int");
        }

        public Child(int x, int y) : base()
        {
            {
                Console.WriteLine("Child Parameterized Constructor with 2 int");
            }
        }
    }
}
