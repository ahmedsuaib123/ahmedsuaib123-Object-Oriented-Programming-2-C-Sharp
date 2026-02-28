using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cricket_Player_Management_System
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player[] players = new Player[4];
            players[0] = new Batsman("P-1", "Tom Latham", "New Zealand", 6789, 57.3, 183);
            players[1] = new Bowler("P-2", "Taskin Ahmed", "Bangladesh", 104, 23.2);
            players[2] = new All_Rounder("P-3", "Glenn Maxwell", "Australia", 7590, 98);
            players[3] = new All_Rounder("P-4", "Sam Curran", "England", 781, 60);

            for (int i = 0; i < players.Length; i++)
            {
                if (players[i] != null)
                {
                    players[i].ShowInfo();
                    Console.WriteLine();
                }
            }
        }
    }
}
