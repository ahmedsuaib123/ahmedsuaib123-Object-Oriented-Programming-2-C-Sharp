using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_Exam
{
    internal class Player : Member
    {
        private int _salary;
        private string _playingPosition;
        private int _currentRank;

        public Player() : base()
        {
            _salary = 0;
            _playingPosition = null;
            _currentRank = 0;
        }

        public Player(string _id, string _name, Address _address,int _salary,string _playingPosition,int _currentRank) : base(_id, _name, _address)
        {
            this._salary= _salary;
            this._playingPosition = _playingPosition;
            this._currentRank = _currentRank;
        }

        public int Salary
        {
            get
            {
                return this._salary;
            }

            set
            {
                this._salary = value;
            }
        }

        public string PlayingPosition
        {
            get
            {
                return this._playingPosition;
            }

            set
            {
                this._playingPosition = value;
            }
        }

        public int CurrentRank
        {
            get
            {
                return this._currentRank;
            }

            set
            {
                this._currentRank= value;
            }
        }

        public bool PlayingStatus()
        {
            if (CurrentRank >= 75 && CurrentRank <= 100)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public static void GetAllDetails(Player p)
        {
            Console.WriteLine("ID : " + p.Id);
            Console.WriteLine("Name : " + p.Name);
            Console.WriteLine("Address : " + p.Address);
            Console.WriteLine("Salary : "+p.Salary);
            Console.WriteLine("Playing Position : "+p.PlayingPosition);
            Console.WriteLine("Current Rank : "+p.CurrentRank);
        }
    }
}
