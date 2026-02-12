using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CSProj.Class_Library.Accounts.Statistics
{
    public class PlayerStats
    {
        //player stats attributes
        [JsonPropertyName("ID")] public int ID {  get; set; }
        [JsonPropertyName("TotalTime")] public float TotalTime { get; set; }
        [JsonPropertyName("CheckersTime")] public float CheckersTime { get; set; }
        [JsonPropertyName("Connect4Time")] public float Connect4Time { get; set; }
        [JsonPropertyName("BattleshipsTime")] public float BattleshipsTime { get; set; }
        [JsonPropertyName("WinLossRatios")] public int[] WinLossRatios { get; set; }
        [JsonPropertyName("ELOs")] public float[] ELO {  get; set; }
        [JsonPropertyName("Levels")] public float[] Level { get; set; }

        //constructor for JSON Serialization
        public PlayerStats() { }
        
        //constructor for creating created account
        public PlayerStats(int _ID, float _CheckersTime, float _Connect4Time, float _BattleshipsTime, int[] _WLRatio, float[] _ELO, float[] _Level)
        {
            ID = _ID;
            CheckersTime = _CheckersTime;
            Connect4Time = _Connect4Time;
            BattleshipsTime = _BattleshipsTime;
            TotalTime = CheckersTime + Connect4Time + BattleshipsTime;
            WinLossRatios = _WLRatio;
            ELO = _ELO;
            Level = _Level;
        }

        //constructor for creating NEW account
        public PlayerStats(int _ID)
        {
            ID = _ID;
            TotalTime = 0;
            CheckersTime = 0;
            Connect4Time = 0;
            BattleshipsTime = 0;

            //first 3 are wins, last 3 are losses, first 6 are human, last 6 are AI
            WinLossRatios = new int[] {0,0,0,0,0,0,
                                       0,0,0,0,0,0};

            //in groups, first two are checkers, second two are c4, last 2 are battleships, with the first in the pair being human ELO.
            ELO = new float[] { 200, 200, 200, 200, 200, 200 };
            Level = new float[] { 0, 0, 0 };


        }

        public int getID()
        {
            return ID;
        }

    }
}
