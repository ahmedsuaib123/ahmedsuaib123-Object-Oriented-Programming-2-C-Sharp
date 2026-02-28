using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jagged_Array
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[][] jaggedArray1D = new int[3][];

            jaggedArray1D[0][1] = 1;
            jaggedArray1D[0][2]= 2;
            jaggedArray1D[0][3] = 3;
            jaggedArray1D[0][4] = 4;
            jaggedArray1D[0][5] = 5;

            jaggedArray1D[1][0] = 1;
            jaggedArray1D[1][1] = 2;
            jaggedArray1D[1][2] = 3;
            jaggedArray1D[1][3] = 4;
            jaggedArray1D[1][4] = 5;

            jaggedArray1D[2][0] = 1;
            jaggedArray1D[2][1] = 2;
            jaggedArray1D[2][2] = 3;
            jaggedArray1D[2][3] = 4;

            jaggedArray1D[3][0] = 1;
            jaggedArray1D[3][1] = 2;
            jaggedArray1D[3][2] = 3;
            jaggedArray1D[3][3] = 4;

            jaggedArray1D[4][0] = 1;
            jaggedArray1D[4][1] = 2;
            jaggedArray1D[4][2] = 3;
            jaggedArray1D[4][3] = 4;
        }
    }
}
