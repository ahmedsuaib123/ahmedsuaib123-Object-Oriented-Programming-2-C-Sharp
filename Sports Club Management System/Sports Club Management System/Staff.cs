using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Sports_Club_Management_System
{
    internal class Staff : Member
    {
        private string _position;

        public Staff() : base()
        {

        }

        public Staff(string _id, string _name, Address _address,string _position) : base(_id, _name, _address)
        {
            this._position = _position;
        }

        public string Position
        {
            get { return _position; }
            set { _position = value; }
        }

        public static void GetAllDetails(Staff s)
        {
            //base.GetAllDetails();
            Console.WriteLine("ID : " + s.Id);
            Console.WriteLine("Name : " + s.Name);
            Console.WriteLine("Address : " + s.Address.ToString());
            Console.WriteLine();
        }

        public void PlayerStatus(Player p)
        {
            Console.WriteLine("=== Checking Player Eligibility ===");

            if (p.CurrentRank >= 75 && p.CurrentRank <= 100)
            {
                Console.WriteLine("✅ Player is eligible to play the next match.\n");
            }
            else
            {
                Console.WriteLine("❌ Player is NOT eligible to play the next match.\n");
            }

            p.GetAllDetails();
            Console.WriteLine();

            GetAllDetails(this);
        }
    }
}
