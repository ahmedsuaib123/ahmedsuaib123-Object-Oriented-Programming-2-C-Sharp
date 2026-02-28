using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Team_Selection_System
{
    internal class Person
    {
        private string _id;
        private string _name;
        private string _address;

        public Person()
        {

        }

        public Person(string _id,string _name,string _address)
        {
            this._id = _id;
            this._name = _name;
            this._address = _address;
        }

        public string Id
        {
            get
            {
                return this._id;
            }
            set
            {
                this._id = value;
            }
        }

        public string Name
        {
            get
            {
                return this._name;
            }
            set
            {
                this._name=value;
            }
        }

        public string Address
        {
            get
            {
                return this._address;
            }

            set
            {
                this._address = value;
            }
        }

        public static void SHowDetails(Person p)
        {
            Console.WriteLine("ID : "+p.Id);
            Console.WriteLine("Name : " + p.Name);
            Console.WriteLine("Address : "+p.Address);
        }
    }
}
