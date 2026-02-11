using CSProj.Class_Library.Accounts;
using CSProj.Class_Library.Accounts.Statistics;
using System;
using System.Collections.Generic;
using System.Linq;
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
                ImpactOfEloChange = 0;
            }
            else if(Player1ELO < Player2ELO - 500 || Player1ELO - 500 > Player2ELO)
            {
                ImpactOfEloChange = 1;
            }
            else if(Player1ELO < Player2ELO - 300 || Player1ELO - 300 > Player2ELO)
            {
                ImpactOfEloChange = 2;
            }
            else if(Player1ELO < Player2ELO - 100 || Player1ELO - 100 > Player2ELO)
            {
                ImpactOfEloChange = 3;
            }
            else if(Player1ELO < Player2ELO - 40 || Player1ELO - 40 > Player2ELO)
            {
                ImpactOfEloChange = 4;
            }




            //needs to consider the amount of pieces that the two players have afterwards, the ones with more peices get more elo points

            //also consider the win loss ratio of the playes as well, since a player that has lost more than they won will have a less harsh impact on elo

            //obviously, the losing player will more often than not - lose elo.

            return new int[] { 1, 2 };
        }

        public void MoveImpacts()
        {
            //need to consider the differences in the node points of each move the player makes, so an alg that takes the grid data, turns it into a node and finds its score and adds that to a total 'game score' value.

            //a player which has a high average node score will get a better impact on their node score
        }








    }
}
