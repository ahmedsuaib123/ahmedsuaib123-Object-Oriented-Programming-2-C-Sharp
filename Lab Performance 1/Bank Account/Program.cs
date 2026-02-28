using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Account
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Account a1=new Account();
            a1.ShowInformation();

            Account a2 =new Account();
            a2.AccName = "Suaib Ahmmed Nafees";
            a2.Acid = "1001";
            a2.Balance = 0.0;
            a2.ShowInformation();
            Console.WriteLine();

            a2.Deposit(1000.00);
            a2.ShowInformation();
            Console.WriteLine();

            a2.Withdraw(500.00);
            a2.ShowInformation();
            Console.WriteLine();

            Account a3 = new Account();
            a3.AccName = "Abir Tirtha Das";
            a3.Acid = "1002";
            a3.Balance = 0.0;
            a3.ShowInformation();
            Console.WriteLine();

            a3.Deposit(1000.00);
            a3.ShowInformation();
            Console.WriteLine();

            a3.Transfer(400.00, a2);
            //a3.ShowInformation();

            Console.WriteLine();

            //Account a4 = new Account();

            //Console.Write("Enter Account Name: ");
            //a4.AccName=Console.ReadLine();

            //Console.Write("Enter Account ID: ");
            //a4.Acid=Console.ReadLine();

            //Console.Write("Enter Balance: ");
            //a4.Balance=double.Parse(Console.ReadLine());
            //Console.WriteLine();

            Account a4 = a2;
            a4.ShowInformation();

        }
    }
}
