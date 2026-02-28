using System;
//using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1D Array
            // type[] arrayName=new typeName[size];

            int[] array1D = new int[5];
            //int[] array1D = new int[5] { 1, 2, 3, 4, 5 };
            //int[] array1D = new int[] { 1,2,3,4,5};

            array1D[0] = 10;
            array1D[1] = 20;
            array1D[2] = 30;
            array1D[3] = 40;
            array1D[4] = 50;

            Console.WriteLine("----Single-Dimensional Array----");
            Console.WriteLine(array1D);
            Console.WriteLine(array1D.Length);
            Console.WriteLine(array1D.Rank);

            for (int i=0;i<array1D.Length;i++)
            {
                Console.Write(array1D[i] + " ");
            }
            Console.WriteLine();

            // 2D Array
            int[,] array2D = new int[3, 2];
            //int[,] array2D = new int[,] { { 1,2 },{ 3,4 },{ 5, 6 } };
            //int[,] array2D = new int[3,2] { { 1,2 },{ 3,4 },{ 5, 6 } };

            array2D[0, 0] = 10;
            array2D[0, 1] = 20;
            array2D[1, 0] = 30;
            array2D[1, 1] = 40;
            array2D[2, 0] = 50;
            array2D[2, 1] = 60;

            Console.WriteLine("----Multi-Dimensional Array----");
            Console.WriteLine(array2D);
            Console.WriteLine(array2D.Rank);
            Console.WriteLine(array2D.GetLength(0)); // Length Of Row
            Console.WriteLine(array2D.GetLength(1)); // Length Of Column

            for (int i=0;i<array2D.GetLength(0);i++)
            {
                for (int j=0;j<array2D.GetLength(1);j++)
                {
                    Console.Write(array2D[i,j] + " ");
                }
                Console.WriteLine() ;
            }
        }
    }
}
