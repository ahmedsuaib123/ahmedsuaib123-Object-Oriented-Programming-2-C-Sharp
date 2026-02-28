using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Multicast_Delegates
{
    internal class Program
    {

        public delegate void PrintHandler(string name);
        static void Main(string[] args)
        {
            PrintHandler printHandler = Hello;
            //printHandler += GoodBye;

            //printHandler("Abir Tirtha Das");

            PrintHandler printHandler1 = GoodBye;
            PrintHandler printHandler2 = printHandler+printHandler1;

            printHandler2.Invoke("Abir Tirtha Das");
        }

        public static void Hello(string name)
        {
            Console.WriteLine("Hello, "+name);
        }

        public static void GoodBye(string name)
        {
            Console.WriteLine("Good Bye, " + name);
        }
    }
}
