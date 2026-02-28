using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Team_Selection_System
{
    internal class Player : Person
    {
        private int _performanceRate;
        private int _noofgoal;
        private string _playingPosition;

        public Player() : base()
        {

        }

        public Player(string _id, string _name, string _address,int _performanceRate,int _noofgoal, string _playingPosition) : base(_id, _name, _address)
        {
            this._performanceRate = _performanceRate;
            this._noofgoal = _noofgoal;
            this._playingPosition = _playingPosition;
        }

        public int PerformanceRate
        {
            get
            {
                return this._performanceRate;
            }

            set
            {
                this._performanceRate = value;
            }
        }

        public int Noofgoal
        {
            get
            {
                return this._noofgoal;
            }

            set
            {
                this._noofgoal= value;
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
                this._playingPosition= value;
            }
        }


    }
}
