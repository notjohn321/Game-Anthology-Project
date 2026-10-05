using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;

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
        [JsonPropertyName("EXPs")] public float[] EXPs { get; set; }

        //constructor for JSON Serialization
        public PlayerStats() { }

        //JSON commands
        JSONCommands JSONcommands = new JSONCommands();
        
        //constructor for creating created account
        public PlayerStats(int _ID, float _CheckersTime, float _Connect4Time, float _BattleshipsTime, int[] _WLRatio, float[] _ELO, float[] _EXPs)
        {
            ID = _ID;
            CheckersTime = _CheckersTime;
            Connect4Time = _Connect4Time;
            BattleshipsTime = _BattleshipsTime;
            TotalTime = CheckersTime + Connect4Time + BattleshipsTime;
            WinLossRatios = _WLRatio;
            ELO = _ELO;
            EXPs = _EXPs;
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
            EXPs = new float[] { 0, 0, 0 };


        }

        public void updateStats(int newElo, int newTime, float newEXP, bool wonGame, bool vsAI, int gamePlayed)
        {
            TotalTime += newTime;

            switch (gamePlayed)
            {
                case 0: //checkers
                    
                    //update time and EXP
                    CheckersTime += newTime;
                    EXPs[0] += newEXP;


                    if (!vsAI)
                    {
                        //update values
                        ELO[0] = newElo;
                        
                        if (wonGame)
                        {
                            WinLossRatios[0] += 1;
                        }
                        else
                        {
                            WinLossRatios[3] += 1;
                        }


                    }
                    else
                    {
                        ELO[1] = newElo;

                        if (wonGame)
                        {
                            WinLossRatios[6] += 1;
                        }
                        else
                        {
                            WinLossRatios[9] += 1;
                        }
                    }

                    break;
                case 1: //connect four
                    Connect4Time += newTime;
                    EXPs[1] += newEXP;

                    if (!vsAI)
                    {
                        ELO[2] = newElo;

                        if (wonGame)
                        {
                            WinLossRatios[1] += 1;
                        }
                        else 
                        {
                            WinLossRatios[4] += 1;
                        }
                    }
                    else
                    {
                        ELO[3] = newElo;

                        if (wonGame)
                        {
                            WinLossRatios[7] += 1;
                        }
                        else
                        {
                            WinLossRatios[10] += 1;
                        }
                    }

                    break;


                case 3: //battleships
                    BattleshipsTime += newTime;
                    EXPs[2] += newEXP;

                    if (!vsAI)
                    {
                        ELO[4] = newElo;

                        if (wonGame)
                        {
                            WinLossRatios[2] += 1;
                        }
                        else
                        {
                            WinLossRatios[5] += 1;
                        }
                    }
                    else
                    {
                        ELO[5] = newElo;

                        if (wonGame)
                        {
                            WinLossRatios[8] += 1;
                        }
                        else
                        {
                            WinLossRatios[11] += 1;
                        }
                    }
                    break;
                default:
                    MessageBox.Show("did not enter gamePlayed correctly.");
                    break;

            }

            //get the stats list
            List<PlayerStats> stats = JSONcommands.DeSerializePlayerStats();

            bool foundAccount = false;

            //go until you find the correct account in the PlayerStats List
            for(int i = 0; i < stats.Count; i++)
            {
                if (stats[i].ID == this.ID)
                {
                    stats[i] = this;
                    foundAccount = true;
                }
            }

            if (!foundAccount)
            {
                stats.Add(this);
            }

            //serialize list into the JSON file
            JSONcommands.SerializePlayerStats(stats);

        }

        public int getID()
        {
            return ID;
        }

    }
}
