using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cricket_Player_Management_System
{
    internal class All_Rounder : Player
    {

        private int _totalRuns;
        private int _totalWickets;

        public All_Rounder(string _playerId, string _playerName, string _teamName, int _totalRuns, int _totalWickets) :base(_playerId, _playerName, _teamName)
        {
            this._totalRuns = _totalRuns;
            this._totalWickets = _totalWickets;
        }

        public int TotalRuns
        {
            get { return this._totalRuns; }
            set { this._totalRuns = value; }
        }

        public int TotalWickets
        {
            get { return this._totalWickets; }
            set { this._totalWickets = value; }
        }
        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine("Total Runs : "+TotalRuns);
            Console.WriteLine("Total Wickets : "+TotalWickets);
        }
    }
}
