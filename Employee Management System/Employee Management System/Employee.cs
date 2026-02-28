using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Management_System
{
    internal class Employee
    {
        private string _id;
        private string _name;
        private double _salary;
        private MidDate _joiningDate;

        public Employee() { }

        public Employee(string _id,string _name,double _salary,MidDate _joiningDate)
        {
            this._id = _id;
            this._name = _name;
            this._salary = _salary;
            this._joiningDate = _joiningDate;
        }

        public string Id
        {
            get { return this._id; }
            set { this._id = value; }
        }

        public string Name
        {
            get { return this._name; }
            set { this._name = value; }
        }

        public double Salary
        {
            get { return this._salary; }
            set { this._salary = value; }
        }

        public MidDate JoiningDate
        {
            get { return this._joiningDate; }
            set { this._joiningDate = value; }
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine("Employee ID : "+Id);
            Console.WriteLine("Employee Name : " + Name);
            Console.WriteLine("Employee Salary : " + Id);
            Console.WriteLine("Employee Joining Date : " + JoiningDate);


        }


    }
}
