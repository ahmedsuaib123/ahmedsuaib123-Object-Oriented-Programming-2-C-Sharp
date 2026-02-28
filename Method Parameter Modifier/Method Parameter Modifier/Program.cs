using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Method_Parameter_Modifier
{
    internal class Program
    {
        // Value or Default Parameter Modifier
        public static void Swap(int x,int y)
        {
            int temp = x;
            x = y;
            y = temp;
        }

        // ref(Refernce) Parameter Modifier
        public static void Swap(ref int x, ref int y)
        {
            int temp = x;
            x = y;
            y = temp;
        }

        // Out(Output) Parameter Modifier
        public static void Calculation(int x, int y, out int add, out int sub, out int mul, out int div)
        {
            add = x + y;
            sub = x - y;
            mul = x * y;
            div = x / y;
        }

        // Params(Parameter) Parameter Modifier
        public static void Print(params int[] numbers)
        {
            Console.Write("There are {0} numbers of elements: ",numbers.Length);
            for (int i=0;i<numbers.Length;i++)
            {
                Console.Write(numbers[i]+" ");
            }
            Console.WriteLine();
        }

        public static void Print(params object[] numbers)
        {
            Console.Write("There are {0} numbers of elements: ", numbers.Length);
            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write(numbers[i] + " ");
            }
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            int a = 10, b = 5, n1, n2, n3, n4;

            Console.WriteLine("----Value or Default Parameter Modifier----");

            Console.WriteLine("Before Swapping {0} & {1} ",a,b);

            Swap(a,b);
            Console.WriteLine("After Swapping {0} & {1} ", a, b);

            Console.WriteLine("----Reference(ref) Parameter Modifier----");

            Console.WriteLine("Before Swapping {0} & {1} ", a, b);

            Swap(ref a, ref b);
            Console.WriteLine("After Swapping {0} & {1} ", a, b);

            Console.WriteLine("----Output(out) Parameter Modifier----");
            Calculation(a,b,out n1,out n2,out n3,out n4);
            Console.WriteLine("Addition: "+n1);
            Console.WriteLine("Substraction: " + n2);
            Console.WriteLine("Multiplication: " + n3);
            Console.WriteLine("Division: " + n4);

            Console.WriteLine("----Parameters(params) Parameter Modifier----");
            Print(5,10);
            //Print();
            Print(1, 2, 4);
            Print(1, 2, 3, 4, 5);
            Print(new int[] {1,2,3,4,5,6,7,7});

            Print(10, 25.5f,"AIUB",200.00132424242,true);
            Print(10, 25.5f, 200.00, true);
            Print(10, 25.5f, true);
            Print(true);
            Print(25.5f);
            Print("AIUB");


        }
    }
}
