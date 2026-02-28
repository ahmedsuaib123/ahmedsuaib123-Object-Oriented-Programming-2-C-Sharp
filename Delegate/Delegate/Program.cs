using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Delegate
{
    internal class Program
    {
        //public static void Hello(string message)
        //{
        //    Console.WriteLine(message);
        //}

        //public static void Hello2(string message)
        //{
        //    Console.WriteLine(message+2);
        //    Console.WriteLine(message+2);
        //}

        //public delegate void HelloDelegate(string message);

        public delegate int CalculatorHandler(int firstNumber, int secondNumber);

        static void Main(string[] args)
        {
            //Hello("Hello from main");

            //HelloDelegate hd=new HelloDelegate(Hello);

            //hd("Hello from delegate");

            //hd.Invoke("Hello from delegate invoke");

            //hd = Hello2;

            //hd("Hello from delegate 2");

            Student student = new Student();

            //CalculatorHandler calculatorHandler = new CalculatorHandler(Add);

            CalculatorHandler calculatorHandler = Add;

            //calculatorHandler.Invoke(10,20);

            //int result = calculatorHandler(10, 20);

            //Console.WriteLine(result);

            InvokeDelegates(calculatorHandler);
            InvokeDelegates(calculatorHandler,12,40);

            CalculatorHandler calculatorHandler1 = Sub;

            InvokeDelegates(calculatorHandler1);
            InvokeDelegates(calculatorHandler1, 12, 40);

            //Anonymous Method
            CalculatorHandler calculatorHandler2 = delegate (int firstNumber, int secondNumber)
            {
                return firstNumber * secondNumber;
            };

            InvokeDelegates(calculatorHandler2);

            InvokeDelegates(calculatorHandler2,10,40);

            //Lambda Expression
            CalculatorHandler calculatorHandler3 =  (int firstNumber, int secondNumber)=>firstNumber = secondNumber;

            //Lambda Statement
            CalculatorHandler calculatorHandler4 = (int firstNumber, int secondNumber)
            {
                return firstNumber = secondNumber;
            }
            ;
        }

        public static int Add(int firstNumber, int secondNumber)
        {
            return firstNumber + secondNumber;
        }

        public static int Sub(int firstNumber, int secondNumber)
        {
            return firstNumber - secondNumber;
        }

        public static void InvokeDelegates(CalculatorHandler calculatorHandler)
        {
            int result = calculatorHandler(10, 20);
            Console.WriteLine("Result is : "+result);
        }

        public static void InvokeDelegates(CalculatorHandler calculatorHandler, int firstNumber, int secondNumber)
        {
            int result = calculatorHandler(firstNumber, secondNumber);
            Console.WriteLine("Result is : " + result);
        }

    }
}
