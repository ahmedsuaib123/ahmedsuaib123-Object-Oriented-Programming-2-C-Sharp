using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP2_FInal_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Addition(2, 3);
            Addition(2, 3,4);
           // Addition(2, 3,4,5);

        }

        //static void Addition(int a,int b)
        //{
        //    int sum = a + b;
        //    Console.WriteLine(sum);
        //}

        static void Addition(int a, int b,int c)
        {
            int sum = a + b+c;
            Console.WriteLine(sum);

        }

        //static void Addition(int a, int b,int c,int d)
        //{
        //    int sum = a + b+c+d;
        //    Console.WriteLine(sum);
        //}

        static void Addition(int a, int b, int c=0, int d=0)
        {
            int sum = a + b + c + d;
            Console.WriteLine(sum);
        }

    }
}
