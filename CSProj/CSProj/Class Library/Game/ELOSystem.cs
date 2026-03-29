using CSProj.Class_Library.Accounts;
using CSProj.Class_Library.Accounts.Statistics;
using CSProj.Class_Library.Trees;
using CSProj.Class_Library.Trees.Connect_Four;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace CSProj.Class_Library.Game.UserControls
{
    public class ELOSystem
    {
        //various classes for commands
        private MainWindow main = (MainWindow)Application.Current.MainWindow;
        private AccountCommands acc = new AccountCommands();

        //the elo of the players
        int Player1ELO = 0;
        int Player2ELO = 0;

        int Player1NewELO = 0;
        int Player2NewELO = 0;

        //the node scores of the players
        int Player1TotalNodeScore = 0;
        int Player2TotalNodeScore = 0;

        int Player1AverageNodeScore = 0;
        int Player2AverageNodeScore = 0;

        //moves made by each player
        int Player1Moves = 0;
        int Player2Moves = 0;

        //impact due to elo
        int ImpactOfEloChange = 0;

        //determines whether the game is versus an AI
        private bool vsAI = false;
        
        public void setVsAI(bool _vsAI)
        {
            vsAI = _vsAI;
        }
        
        public bool getVsAI()
        {
            return vsAI;
        }

        //elo bounds are from 50 to 1000
        public int[] CalculateEloOfPlayers(bool Player1Won, bool vsAI)
        {
            //--------------------------------consider differences between elo of players
            //define the two player accounts
            PlayerAccount player1 = main.gameController.player1Account;
            PlayerAccount player2 = main.gameController.player2Account;

            //define player 1 stats
            PlayerStats player1Stats = acc.ReturnPlayerStats(ref player1);

            //find the elo of both players
            if (!vsAI)
            {
                //done here to prevent null errors.
                PlayerStats player2Stats = acc.ReturnPlayerStats(ref player2);

                Player1ELO = (int)player1Stats.ELO[0];
                Player2ELO = (int)player2Stats.ELO[0];
            }
            else
            {
                Player1ELO = (int)player1Stats.ELO[1];
                Player2ELO = main.gameController.CheckersOpp.returnELO();
            }

            //update playerNewElos
            Player1NewELO = Player1ELO;
            Player2NewELO = Player2ELO;

            //look at different bounds, first if its very far away, then if its minorly far away.
            //LARGE DIFFERENCES RESULT IN LESSER IMPACT ON ELO CHANGE
            //IF A LOW ELO PLAYER WINS AGAINST A HIGHER ELO PLAYER, THE DIFFERENCES SHOULD BE BIG, OTHERWISE, SMALL.

            //Player1Elo Less than Player2Elo.
            if(Player1ELO < Player2ELO - 700)
            {
                if (Player1Won)
                {
                    ImpactOfEloChange = 4;
                }
                else
                {
                    ImpactOfEloChange = 0;
                }
            }
            else if(Player1ELO < Player2ELO - 500)
            {
                if (Player1Won)
                {
                    ImpactOfEloChange = 4;
                }
                else
                {
                    ImpactOfEloChange = 1;
                }
            }
            else if(Player1ELO < Player2ELO - 300)
            {
                if (Player1Won)
                {
                    ImpactOfEloChange = 3;
                }
                else
                {
                    ImpactOfEloChange = 2;
                }
            }
            else if(Player1ELO < Player2ELO - 100)
            {
                ImpactOfEloChange = 3;
                
            }
            else if(Player1ELO < Player2ELO - 40)
            {
                ImpactOfEloChange = 4;
            }
            else if (Player2ELO < Player1ELO - 700) //Player2Elo Less than Player1Elo
            {
                if (!Player1Won)
                {
                    ImpactOfEloChange = 4;
                }
                else
                {
                    ImpactOfEloChange = 0;
                }
            }
            else if (Player2ELO < Player1ELO - 500)
            {
                if (!Player1Won)
                {
                    ImpactOfEloChange = 4;
                }
                else
                {
                    ImpactOfEloChange = 1;
                }
            }
            else if (Player2ELO < Player1ELO - 300)
            {
                if (!Player1Won)
                {
                    ImpactOfEloChange = 3;
                }
                else
                {
                    ImpactOfEloChange = 2;
                }
            }
            else if (Player2ELO < Player1ELO - 100)
            {

                ImpactOfEloChange = 3;

            }
            else if (Player2ELO < Player1ELO - 40)
            {
                ImpactOfEloChange = 4;
            }


            //--------------------------------needs to consider the amount of pieces that the two players have afterwards, the ones with more pieces get more elo points

            //define grid data
            object[,] gridData = main.gameController.currentGrid.returnGridData();

            //counters for the number of each pieces
            int player1Pieces = 0; 
            int player2Pieces = 0;

            switch (main.gameController.WhichGame)
            {
                case 0: //CHECKERS

                    //iterate through gridData
                    for (int i = 0; i < 8; i++)
                    {
                        for (int j = 0; j < 8; j++)
                        {
                            //find all the checkersPieces
                            if (gridData[i, j].GetType() == typeof(CheckersPiece))
                            {

                                //count the pieces
                                CheckersPiece currentPiece = (CheckersPiece)gridData[i, j];
                                if (currentPiece.Player1)
                                {
                                    player1Pieces++;
                                }
                                else
                                {
                                    player2Pieces++;
                                }
                            }
                        }
                    }
                    break;
                case 1: //CONNECT FOUR

                    //iterate through gridData
                    for (int i = 0; i < 6; i++)
                    {
                        for(int j = 0; j < 7; j++)
                        {
                            //find all the ConnectFourPieces
                            if (gridData[i,j].GetType() == typeof(ConnectFourPiece))
                            {

                                ConnectFourPiece currentPiece = (ConnectFourPiece)gridData[i,j];
                                if (currentPiece.Player1)
                                {
                                    player1Pieces++;
                                }
                                else
                                {
                                    player2Pieces++;
                                }
                            }
                        }
                    }

                    break;
                case 2: //BATTLESHIPS
                    break;
                default:
                    break;
            }
            

            


            //--------------------------------clamp impact within bounds
            if (ImpactOfEloChange < 0)
            {
                ImpactOfEloChange = 0;
            }
            else if(ImpactOfEloChange > 4)
            {
                ImpactOfEloChange = 4;
            }


            //--------------------------------Calculate initial ELO loss/gain via ImpactOfEloChange
           
            int EloChange = (int)((55/4)*ImpactOfEloChange)+5;


            //compare the piece amounts and determine impact of elo
            if (player1Pieces - 4 > player2Pieces || player2Pieces - 4 > player1Pieces)
            {
                EloChange += 8;
            }
            else if (player1Pieces != player2Pieces)
            {
                EloChange += 3;
            }


            //--------------------------------also consider the win loss ratio of the playes as well, since a player that has lost more than they won will have a less harsh impact on elo

            //find the win loss ratios for checkers for the two players
            int[] player1WinLoss = new int[2];
            int[] player2WinLoss = new int[2];

            //comparison to use the right indexes
            if (!vsAI)
            {
                PlayerStats player2Stats = acc.ReturnPlayerStats(ref player2);

                player1WinLoss[0] = player1Stats.WinLossRatios[0];
                player1WinLoss[1] = player1Stats.WinLossRatios[1];

                player2WinLoss[0] = player2Stats.WinLossRatios[0];
                player2WinLoss[1] = player2Stats.WinLossRatios[1];
            }
            else
            {
                player1WinLoss[0] = player1Stats.WinLossRatios[6];
                player1WinLoss[1] = player1Stats.WinLossRatios[7];

            }

            //check which side is bigger and by how much


            if (player1WinLoss[0] >= player1WinLoss[1] || !vsAI && player2WinLoss[0] >= player2WinLoss[1])      //if wins are >= losses
            {
                EloChange -= 5;
            }
            else if (player1WinLoss[0] < player1WinLoss[1] || !vsAI && player2WinLoss[0] < player2WinLoss[1])  //if wins are < losses
            {
                EloChange += 7;
            }


            //--------------------------------clamp elo difference between 0 and 75
            if (EloChange > 75)
            {
                EloChange = 75;
            }
            else if (EloChange < 0)
            {
                EloChange = 0;
            }

            //--------------------------------find new elo of each player
            if (Player1Won)
            {
                Player1NewELO += EloChange;
                Player2NewELO -= EloChange;
            }
            else
            {
                Player2NewELO += EloChange;
                Player1NewELO -= EloChange;
            }

            //--------------------------------take into account MoveImpacts()

            
            //if versus AI, it would not be fair to count the skill of player 2's moves, as they would [pretty much] always have an increase in ELO.
            if (!vsAI)
            {
                //find the average node score
                Player1AverageNodeScore = Player1TotalNodeScore / Player1Moves;
                Player2AverageNodeScore = Player2TotalNodeScore / Player2Moves;


                //whichever player has the higher average score gets a bonus to their ELO.
                if (Player1AverageNodeScore > Player2AverageNodeScore)
                {
                    Player1NewELO += 7;
                }
                else if (Player1AverageNodeScore < Player2AverageNodeScore)
                {
                    Player2NewELO += 7;
                }
            }
            

            //--------------------------------return the new ELOs
            return new int[] { Player1ELO, Player1NewELO, Player2ELO, Player2NewELO };
        }

        //turns a gridData into a node and finds the score of that node.
        public void MoveImpacts(object[,] gridData, bool Player1)
        {
            switch (main.gameController.WhichGame)
            {
                case 0: //CHECKERS
                    
                    //define node
                    CheckersNode checkersNode = new CheckersNode();
                    checkersNode.gridData = gridData;

                    //find that nodes' score
                    checkersNode.TurnIntoScore(0);

                    //add to total
                    if (Player1)
                    {
                        Player1TotalNodeScore += checkersNode.NodeScore;
                        Player1Moves++;
                    }
                    else
                    {
                        Player2TotalNodeScore += checkersNode.NodeScore;
                        Player2Moves++;
                    }
                    break;

                case 1: //CONNECT FOUR

                    //define node
                    ConnectFourNode C4node = new ConnectFourNode();
                    C4node.gridData = gridData;

                    //find that nodes' Score
                    C4node.TurnIntoScore(Player1);

                    //add to total
                    if (Player1)
                    {
                        Player1TotalNodeScore += C4node.NodeScore;
                        Player1Moves++;
                    }
                    else
                    {
                        Player2TotalNodeScore += C4node.NodeScore;
                        Player2Moves++;
                    }

                    break;

                default:
                    break;
            }
        }

        public void ClearValues()
        {
            ImpactOfEloChange = 0;
            Player1Moves = 0;
            Player2Moves = 0;

            Player1TotalNodeScore = 0;
            Player2TotalNodeScore = 0;

            Player1ELO = 0;
            Player2ELO = 0;
        }







    }
}
