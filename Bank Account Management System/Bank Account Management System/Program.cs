using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Account_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BankAccount b1=new BankAccount();
            b1.ShowDetails();

            BankAccount b2=new BankAccount(1001,"Ahmmed",5000.00);
            b2.ShowDetails();
        }
    }
}
