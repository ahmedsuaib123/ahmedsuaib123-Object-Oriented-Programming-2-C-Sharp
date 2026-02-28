using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cricket_Player_Management_System
{
    internal class Bowler:Player
    {
        private int _totalWickets;
        private double _bowlingAverage;

        public Bowler(string _playerId, string _playerName, string _teamName,int _totalWickets,double _bowlingAverage):base(_playerId, _playerName, _teamName)
        {
            this._totalWickets = _totalWickets;
            this._bowlingAverage = _bowlingAverage;
        }

        public int TotalWickets
        {
            get { return this._totalWickets; }
            set { this._totalWickets = value; }
        }

        public double BowlingAverage
        {
            get { return this._bowlingAverage; }
            set { this._bowlingAverage = value; }
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine("Total Wickets   : "+TotalWickets);
            Console.WriteLine("Bowling Average : "+BowlingAverage);
        }
    }
}
