using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    internal class Parent : Grand_Parent
    {
        public int id2;

        public Parent() : base()
        {
            Console.WriteLine("Parent Default Constructor");
        }

        public Parent(int x) : this()
        {
            Console.WriteLine("Parent Parameterized Constructor with 1 int");
        }
    }
}
