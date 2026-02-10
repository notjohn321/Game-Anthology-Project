using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSProj.Class_Library.Game.UserControls
{
    internal class ELOSystem
    {
        //the elo of the players
        int Player1ELO = 0;
        int Player2ELO = 0;

        //the node scores of the players
        int Player1AverageNodeScore = 0;
        int Player2AverageNodeScore = 0;

        //moves made by each player
        int Player1Moves = 0;
        int Player2Moves = 0;

        public int[] FindELOofPlayers()
        {
            //consider differences between elo of players
            return new int[] { 1, 2 };
        }

        public void MoveImpacts()
        {
            //need to consider the differences in the node points of each move the player makes, so an alg that takes the grid data, turns it into a node and finds its score and adds that to a total 'game score' value.

            //a player which has a high average node score will get a better impact on their node score
        }


        //needs to consider the difference between the elos of the players

        //needs to consider the amount of pieces that the two players have afterwards, the ones with more peices get more elo points



        //also consider the win loss ratio of the playes as well, since a player that has lost more than they won will have a less harsh impact on elo

        //obviously, the losing player will more often than not - lose elo.
    }
}
