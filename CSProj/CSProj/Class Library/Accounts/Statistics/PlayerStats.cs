using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSProj.Class_Library.Accounts.Statistics
{
    public class PlayerStats
    {
        //player stats attributes
        int ID {  get; set; }
        float TotalTime { get; set; }
        float CheckersTime { get; set; }
        float Connect4Time { get; set; }
        float BattleshipsTime { get; set; }
        int[] WinLossRatios { get; set; }
        float[] ELO {  get; set; }
        float[] Level { get; set; }


        //constructor
        public PlayerStats() { }
        
        //constructor for creating created account
        public PlayerStats(int _ID, float _CheckersTime, float _Connect4Time, float _BattleshipsTime, int[] _WLRatio, float[] _ELO, float[] _Level)
        {

        }

        //constructor for creating NEW account
        public PlayerStats(int _ID)
        {
            ID = _ID;
            TotalTime = 0;
            CheckersTime = 0;
            Connect4Time = 0;
            BattleshipsTime = 0;

            //first 3 are wins, last 3 are losses
            WinLossRatios = new int[] {0,0,0,0,0,0};
            ELO = new float[] { 200, 200, 200 };
            Level = new float[] { 0, 0, 0 };


        }

    }
}
