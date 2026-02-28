susing System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Class_1
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Console.WriteLine(" First Lab Class OOP2(C#) ");

            string message = "First Lab Class OOP2(C#) ";
            Console.WriteLine(message);

            Console.Write("Enter Name: ");
            string name=Console.ReadLine();

            Console.WriteLine("Entered Name: "+name);

            Console.Write("Enter First Number: ");
            string num1=Console.ReadLine();
            int n1=int.Parse(num1);

            Console.WriteLine("Entered First Number: " + n1);

            Console.Write("Enter Second Number: ");
            string num2 = Console.ReadLine();
            int n2 = int.Parse(num2);

            Console.WriteLine("Entered Second Number: " + n2);

            // String Concatenation
            Console.WriteLine("The Sum of "+n1+" & "+n2+" is "+(n1+n2));

            // Placeholder Indexing 
            Console.WriteLine("The Sum of {0} & {1} is {2}");
            Console.WriteLine("The Sum of {0} & {1} is {2}",n1,n2,(n1+n2));
            Console.WriteLine("The Sum of {n1} & {n2} is {n1+n2}");

            // Using Dollar Sign
            Console.WriteLine("The Sum of {n1} & {n2} is {n1 + n2}");
            Console.WriteLine($"The Sum of {n1} & {n2} is {n1 + n2}");

            // Substraction
            // String Concatenation
            Console.WriteLine("The Subtraction of " + n1 + " & " + n2 + " is " + (n1 - n2));

            // Placeholder Indexing 
            Console.WriteLine("The Subtraction of {0} & {1} is {2}", n1, n2, (n1 - n2));

            // Using Dollar Sign
            Console.WriteLine($"The Subtraction of {n1} & {n2} is {n1 - n2}");

            // Multiplication
            // String Concatenation
            Console.WriteLine("The Multiplication of " + n1 + " & " + n2 + " is " + (n1 * n2));

            // Placeholder Indexing 
            Console.WriteLine("The Multiplication of {0} & {1} is {2}", n1, n2, (n1 * n2));

            // Using Dollar Sign
            Console.WriteLine($"The Multiplication of {n1} & {n2} is {n1 * n2}");

            // Division
            // String Concatenation
            Console.WriteLine("The Division of " + n1 + " & " + n2 + " is " + (n1 / n2));

            // Placeholder Indexing 
            Console.WriteLine("The Division of {0} & {1} is {2}", n1, n2, (n1 / n2));

            // Using Dollar Sign
            Console.WriteLine($"The Division of {n1} & {n2} is {n1 / n2}");
            Console.WriteLine("The Division of "+n1+" & "+n2+" is "+((float)n1 / n2));

        }
    }
}
