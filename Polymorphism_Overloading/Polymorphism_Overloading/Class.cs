using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Polymorphism_Overloading
{
    

    internal class Class
    {
        public void Test()
        {
            Console.WriteLine("Test Method");
        }

        // Method Overloading
        public void Test(int x)
        {
            Console.WriteLine("Test Method with 1 int");
        }

        public void Test(string x)
        {
            Console.WriteLine("Test Method with 1 string");
        }

        public void Test(int y,string x)
        {
            Console.WriteLine("Test Method with 1 int & 1 string");
        }

        public void Test(string y, int x)
        {
            Console.WriteLine("Test Method with 1 string & 1 int");
        }

        public void Test(int y, int x)
        {
            Console.WriteLine("Test Method with 2 int");
        }


        public void Test(string y, string x)
        {
            Console.WriteLine("Test Method with 2 strings");
        }

        public void Test(int x, int y,int z)
        {
            Console.WriteLine("Test Method with 3 int");
        }

        public void Test(string x, string y, string z)
        {
            Console.WriteLine("Test Method with 3 strings");
        }

        static void Main(string[] args)
        {
            Class c=new Class();
            c.Test();
            c.Test(100);
            c.Test("A");
            c.Test(100,"A");
            c.Test("A", 100);
            c.Test(100, 100);
            c.Test("A", "A");
            c.Test(100, 100, 100);
            c.Test("A", "A", "A");
        }
    }
}
