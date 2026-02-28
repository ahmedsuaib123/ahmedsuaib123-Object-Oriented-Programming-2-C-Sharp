using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Access_Modifier
{
    // Case 1: Within the same class in the same assembly/namespace
    public class Class1
    {
        public void Test1() {
            Console.WriteLine("Public Access Modifier Method");
        }

        private void Test2() {
            Console.WriteLine("Private Access Modifier Method");
        }

        protected void Test3()
        {
            Console.WriteLine("Protected Access Modifier Method");
        }

        internal void Test4()
        {
            Console.WriteLine("Internal Access Modifier Method");
        }

        private protected void Test5()
        {
            Console.WriteLine("Private Protected Access Modifier Method");
        }

        internal protected void Test6()
        {
            Console.WriteLine("Internal Protected Access Modifier Method");
        }

        static void Main(string[] args)
        {
            Class1 c=new Class1();
            c.Test1();
            c.Test2();
            c.Test3();
            c.Test4();
            c.Test5();
            c.Test6();

        }
    }
}
