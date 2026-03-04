using CSProj.Class_Library.Game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Ink;

namespace CSProj.Class_Library.Trees.Connect_Four
{
    public class ConnectFourNode : AINode
    {

        public void TurnIntoScore(bool player1)
        {
            bool Consecutive = false;

            //go through each piece in the grid
            foreach (object space in gridData)
            {
                //if the space is a grid space, check the diagonal spaces all around it
                if (space.GetType() == typeof(ConnectFourGridSpace))
                {
                    ConnectFourGridSpace GridSpace = (ConnectFourGridSpace)space;

                    int nodeScoreBefore = NodeScore;

                    //fetch the position of the space
                    int[] pos = GridSpace.getPosition();

                    //check all four diagonals for spaces. All of these include boundary checks
                    if (pos[1] - 1 > 0 && pos[0] - 1 > 0)
                    {
                        if (gridData[pos[1] - 1, pos[0] - 1].GetType() == typeof(ConnectFourPiece))
                        {
                            //define diagonal piece to see if its the same type as the player
                            ConnectFourPiece DiagonalPiece = (ConnectFourPiece)gridData[pos[1] - 1, pos[0] - 1];

                            //if its the same player's piece and we are checking consecutive pieces, then add to the node score.
                            if (DiagonalPiece.Player1 == player1 && Consecutive)
                            {
                                NodeScore++;
                            }
                        }
                    }

                    if (pos[1] - 1 > 0 && pos[0] + 1 < 7)
                    {
                        if (gridData[pos[1] - 1, pos[0] + 1].GetType() == typeof(ConnectFourPiece))
                        {
                            //define diagonal piece to see if its the same type as the player
                            ConnectFourPiece DiagonalPiece = (ConnectFourPiece)gridData[pos[1] - 1, pos[0] + 1];

                            //if its the same player's piece and we are checking consecutive pieces, then add to the node score.
                            if (DiagonalPiece.Player1 == player1 && Consecutive)
                            {
                                NodeScore++;
                            }
                        }
                    }

                    if (pos[1] + 1 < 6 && pos[0] - 1 > 0)
                    {
                        if (gridData[pos[1] + 1, pos[0] - 1].GetType() == typeof(ConnectFourPiece))
                        {
                            //define diagonal piece to see if its the same type as the player
                            ConnectFourPiece DiagonalPiece = (ConnectFourPiece)gridData[pos[1] + 1, pos[0] - 1];

                            //if its the same player's piece and we are checking consecutive pieces, then add to the node score.
                            if (DiagonalPiece.Player1 == player1 && Consecutive)
                            {
                                NodeScore++;
                            }
                        }
                    }

                    if (pos[1] + 1 < 6 && pos[0] + 1 < 7)
                    {
                        if (gridData[pos[1] + 1, pos[0] + 1].GetType() == typeof(ConnectFourPiece))
                        {
                            //define diagonal piece to see if its the same type as the player
                            ConnectFourPiece DiagonalPiece = (ConnectFourPiece)gridData[pos[1] + 1, pos[0] + 1];

                            //if its the same player's piece and we are checking consecutive pieces, then add to the node score.
                            if (DiagonalPiece.Player1 == player1 && Consecutive)
                            {
                                NodeScore++;
                            }
                        }
                    }
                    
                    //if the score of the node is the same, there must not be diagonal pieces, so change Consecutive.
                    if (NodeScore == nodeScoreBefore)
                    {
                        Consecutive = false;
                    }




                }

                //if the space is a player piece, then check consecutiveness before adding to the score
                else if (space.GetType() == typeof(ConnectFourPiece))
                {
                    //check if they're the same player piece
                    ConnectFourPiece GamePiece = (ConnectFourPiece)space;

                    if(GamePiece.Player1 == player1)
                    {
                        //check if we are adding consecutively
                        if (Consecutive)
                        {
                            NodeScore++;
                        }
                        else
                        {
                            Consecutive = true;
                        }
                            
                    }
                    else
                    {
                        Consecutive = false;
                    }
                }

                
            }
        }
    }
}
