using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cricket_Player_Management_System
{
    internal class Player
    {
        private string _playerId;
        private string _playerName;
        private string _teamName;

        public Player()
        {

        }

        public Player(string _playerId,string _playerName, string _teamName)
        {
            this._playerId = _playerId;
            this._playerName = _playerName;
            this._teamName = _teamName;
        }

        public string PlayerId { 
            get {
                return this._playerId; 
            }
            set
            {
                this._playerId = value;
            }
        }

        public string PlayerName
        {
            get { return this._playerName; }
            set { this._playerName = value; }
        }

        public string TeamName
        {
            get { return this._teamName; }
            set { this._teamName = value; }
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine("--------Player Information--------");
            Console.WriteLine("Player ID    : "+PlayerId);
            Console.WriteLine("Player Name  : "+PlayerName);
            Console.WriteLine("Team Name    : "+TeamName);
        }
    }
}
