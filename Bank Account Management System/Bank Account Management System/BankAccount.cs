using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Bank_Account_Management_System
{
    internal class BankAccount
    {
        private int _accountNumber;
        private string _holderName;
        private double _balance;

        private static int _totalAccounts;

        public BankAccount() { }

        public BankAccount(int _accountNumber, string _holderName, double _balance)
        {
            this._accountNumber = _accountNumber;
            this._holderName = _holderName;
            this._balance = _balance;
            _totalAccounts++;
        }

        public int AccountNumber
        {
            get
            {
                return this._accountNumber;
            }
            set
            {
                this._accountNumber = value;
            }
        }

        public string HolderName
        {
            get
            {
                return this._holderName;
            }
            set
            {
                this._holderName = value;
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
        public static int TotalAccounts
        {
            get
            {
                return _totalAccounts;
            }

            set
            {
                _totalAccounts = value;
            }
        }

        public virtual void ShowDetails()
        {
            Console.WriteLine("--------Account Details--------");
            Console.WriteLine("Account Number: "+AccountNumber);
            Console.WriteLine("Holder Name: "+HolderName);
            Console.WriteLine("Balance: "+Balance);
        }
    }
}
