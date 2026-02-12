using CSProj.Class_Library.Accounts;
using CSProj.Class_Library.Accounts.Statistics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace CSProj.Class_Library.Game.UserControls
{
    internal class ELOSystem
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
        int Player1AverageNodeScore = 0;
        int Player2AverageNodeScore = 0;

        //moves made by each player
        int Player1Moves = 0;
        int Player2Moves = 0;

        //impact due to elo
        int ImpactOfEloChange = 0;

        //determines whether the game is versus an AI
        bool vsAI = false;
        
        public ELOSystem(bool _vsAI)
        {
            vsAI = _vsAI;
        }
        
        //elo bounds are from 50 to 1000
        public int[] CalculateEloOfPlayers(bool Player1Won, bool vsAI)
        {
            //--------------------------------consider differences between elo of players

            //define the two player accounts
            PlayerAccount player1 = main.gameController.player1Account;
            PlayerAccount player2 = main.gameController.player2Account;

            //define both the player stats files
            PlayerStats player1Stats = acc.ReturnPlayerStats(ref player1);
            PlayerStats player2Stats = acc.ReturnPlayerStats(ref player2);

            //find the elo of both players
            if (!vsAI)
            {
                Player1ELO = (int)player1Stats.ELO[0];
                Player2ELO = (int)player2Stats.ELO[0];
            }
            else
            {
                Player1ELO = (int)player1Stats.ELO[1];
                Player2ELO = (int)player2Stats.ELO[1];
            }

            //update playerNewElos
            Player1NewELO = Player1ELO;
            Player2NewELO = Player2ELO;

            //look at different bounds, first if its very far away, then if its minorly far away.
            //check the differences here
            if(Player1ELO < Player2ELO - 700 || Player1ELO - 700 > Player2ELO)
            {
                ImpactOfEloChange = 4;
            }
            else if(Player1ELO < Player2ELO - 500 || Player1ELO - 500 > Player2ELO)
            {
                ImpactOfEloChange = 3;
            }
            else if(Player1ELO < Player2ELO - 300 || Player1ELO - 300 > Player2ELO)
            {
                ImpactOfEloChange = 2;
            }
            else if(Player1ELO < Player2ELO - 100 || Player1ELO - 100 > Player2ELO)
            {
                ImpactOfEloChange = 1;
            }
            else if(Player1ELO < Player2ELO - 40 || Player1ELO - 40 > Player2ELO)
            {
                ImpactOfEloChange = 0;
            }


            //--------------------------------needs to consider the amount of pieces that the two players have afterwards, the ones with more pieces get more elo points

            //define grid data
            object[,] gridData = main.gameController.currentGrid.returnGridData();

            //counters for the number of each pieces
            int player1Pieces = 0; 
            int player2Pieces = 0;


            //iterate through gridData
            for (int i = 0; i < 8; i++)
            {
                for(int j = 0; j < 8; j++)
                {
                    //find all the checkersPieces
                    if(gridData[i, j].GetType() == typeof(CheckersPiece))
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

            //compare the piece amounts and determine impact of elo
            if(player1Pieces - 4 > player2Pieces || player2Pieces - 4 > player1Pieces) 
            {
                ImpactOfEloChange += 2;
            }
            else if(player1Pieces > player2Pieces || player2Pieces > player1Pieces)
            {
                ImpactOfEloChange += 1;
            }

            //--------------------------------clamp impact within bounds
            if(ImpactOfEloChange < 0)
            {
                ImpactOfEloChange = 0;
            }
            else if(ImpactOfEloChange > 4)
            {
                ImpactOfEloChange = 4;
            }


            //--------------------------------also consider the win loss ratio of the playes as well, since a player that has lost more than they won will have a less harsh impact on elo

            //find the win loss ratios for checkers for the two players
            int[] player1WinLoss = new int[2];
            int[] player2WinLoss = new int[2];

            //comparison to use the right indexes
            if (!vsAI)
            {
                player1WinLoss[0] = player1Stats.WinLossRatios[0];
                player1WinLoss[1] = player1Stats.WinLossRatios[1];

                player2WinLoss[0] = player2Stats.WinLossRatios[0];
                player2WinLoss[1] = player2Stats.WinLossRatios[1];
            }
            else
            {
                player1WinLoss[0] = player1Stats.WinLossRatios[6];
                player1WinLoss[1] = player1Stats.WinLossRatios[7];

                player2WinLoss[0] = player2Stats.WinLossRatios[6];
                player2WinLoss[1] = player2Stats.WinLossRatios[7];
            }



                //--------------------------------take into account MoveImpacts()

                //--------------------------------alter value for loss of player.

                return new int[] { 1, 2 };
        }

        public void MoveImpacts()
        {
            //need to consider the differences in the node points of each move the player makes, so an alg that takes the grid data, turns it into a node and finds its score and adds that to a total 'game score' value.

            //a player which has a high average node score will get a better impact on their node score
        }








    }
}
