using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Exam
{
    internal class Staff : Member
    {
        private string _position;

        public Staff() : base()
        {
            _position = null;
        }

        public Staff(string _id, string _name, Address _address,string _position) : base(_id, _name, _address)
        {
            this._position = _position;
        }

        public string Position
        {
            get
            {
                return this._position;
            }
            set
            {
                this._position= value;
            }
        }

        public static void GetAllDetails(Staff s)
        {
            Console.WriteLine("ID : " + s.Id);
            Console.WriteLine("Name : " + s.Name);
            Console.WriteLine("Address : " + s.Address);
            Console.WriteLine("Position : " + s.Position);
        }

        public void PlayerStatus(Player p)
        {
            p.PlayingStatus();
            if (p.PlayingStatus()) 
            {
                Console.WriteLine("Player ID : " + p.Id);
                Console.WriteLine("Player Name : " + p.Name);
                Console.WriteLine("Address : " + p.Address);
                Console.WriteLine("Player Status : " + p.PlayingStatus());
            }
            

            GetAllDetails(this);
        }
    }
}
