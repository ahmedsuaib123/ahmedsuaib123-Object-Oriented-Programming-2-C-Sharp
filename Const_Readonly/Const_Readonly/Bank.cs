using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Const_Readonly
{
    internal class Bank
    {
        const int dailyTransactionLimit = 50000; // Class Variable
        readonly int creditLimit; // Instance Variable

        public Bank(int c1)
        {
            this.creditLimit = c1;
            Console.WriteLine("Credit Limit For This Account: $"+c1);
        }
        static void Main(string[] args)
        {
            Bank b1 = new Bank(20000);
            Bank b2 = new Bank(30000);
            Bank b3 = new Bank(50000);

        }
    }
}
