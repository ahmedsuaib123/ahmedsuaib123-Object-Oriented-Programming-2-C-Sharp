using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Exam
{
    internal class Member
    {
        private string _id;
        private string _name;
        private Address _address;

        public Member()
        {
            _id = null;
            _name = null;
            _address = null;
        }

        public Member(string _id,string _name,Address _address)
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
                this._id= value;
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
                this._name= value;
            }
        }

        public Address Address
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

        public static void GetAllDetails(Member m)
        {
            Console.WriteLine("ID : "+m.Id);
            Console.WriteLine("Name : "+m.Name);
            Console.WriteLine("Address : "+m.Address.ToString());

            Console.WriteLine("Salary :"+((Player)m).Salary);
            Console.WriteLine("Playing Position : "+((Player)m).PlayingPosition);
            Console.WriteLine("Current Rank : "+((Player)m).CurrentRank);

            Console.WriteLine(((Staff)m).Position);

        }
    }
}
