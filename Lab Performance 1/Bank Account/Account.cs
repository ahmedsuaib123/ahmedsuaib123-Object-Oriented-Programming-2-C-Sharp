using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Account
{
    internal class Account
    {
        private string _accName;
        private string _acid;
        private double _balance;

        public Account() {
            _accName = "ACCOUNT NAME UNKNOWN";
            _acid = "0000";
            _balance = 0.00;
        }

        public Account(string _accName, string _acid,double _balance) { 
            this._accName = _accName;
            this._acid = _acid;
            this._balance = _balance;
        }

        public string AccName
        {
            get
            {
                return this._accName;
            }

            set
            {
                this._accName = value;
            }
        }

        public string Acid
        {
            get
            {
                return this._acid;
            }

            set
            {
                this._acid = value;
            }
        }

        public double Balance
        {
            get
            {
                return this._balance;
            }

            set
            {
                this._balance = value;
            }
        }

        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                this._balance += amount;
                Console.WriteLine("Deposit is Successfulled");
                Console.WriteLine();
            }
        }

        public void Withdraw(double amount) 
        {
            if (_balance > 0)
            {
                this._balance -= amount;
                Console.WriteLine("Withdraw is Successfulled");
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Withdraw Unavailable");
                Console.WriteLine();
            }
        }

        public void Transfer(double amount, Account receiver)
        {
            if (_balance > 0)
            {
                this._balance -= amount;
                //receiver._balance += amount;
                receiver.Deposit(amount);
                Console.WriteLine("Transfer is Successfulled");
                Console.WriteLine();
                this.ShowInformation();
                Console.WriteLine();
                receiver.ShowInformation();
            }
            else
            {
                Console.WriteLine("Transfer Unavailable");
                Console.WriteLine();
            }
        }

        public void ShowInformation()
        {
            Console.WriteLine("Account Name: "+AccName);
            Console.WriteLine("Account ID: " + Acid);
            Console.WriteLine("Balance: " + Balance);
        }
    }
}
