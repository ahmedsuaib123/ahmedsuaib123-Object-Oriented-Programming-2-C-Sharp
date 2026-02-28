using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cricket_Player_Management_System
{
    internal class Batsman : Player
    {
        private int _totalRuns;
        private double _battingAverage;
        private int _highestRun;

        //public Batsman()
        //{

        //}

        public Batsman(string _playerId, string _playerName, string _teamName, int _totalRuns,double _battingAverage,int _highestRun) : base(_playerId,_playerName,_teamName)
        {
           
            this._totalRuns = _totalRuns;
            this._battingAverage = _battingAverage;
            this._highestRun = _highestRun;
        }

        public int TotalRuns
        {
            get { return this._totalRuns; }
            set { this._totalRuns = value; }
        }

        public double BattingAverage
        {
            get { return this._battingAverage; }
            set { this._battingAverage = value; }
        }

        public int HighestRun
        {
            get { return this._highestRun; }
            set { this._highestRun = value; }
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine("Total Runs : "+TotalRuns);
            Console.WriteLine("Batting Average : "+BattingAverage);
            Console.WriteLine("Highest Run : "+HighestRun);
        }
    }
}
