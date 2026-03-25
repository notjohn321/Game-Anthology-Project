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
        //class that is used to utilize necessary commands to not overuse code.
        ConnectFourCommands connectFourCommands = new ConnectFourCommands();


        //stores the column which a piece was placed into
        public ConnectFourGridSpace movedSpace { get; set; }
        public ConnectFourPiece movedPiece { get; set; }

        public ConnectFourNode()
        {
            
        }
        public void TurnIntoScore(bool player1)
        {
            //defined for point management
            List<int[]> PositionsAroundPieces = new List<int[]>();

            //go through each piece in the grid
            foreach (object space in gridData)
            {
                //if its a player's piece
                if(space.GetType()  == typeof(ConnectFourPiece))
                {
                    //cast to piece
                    ConnectFourPiece piece = (ConnectFourPiece)space;

                    int[] pos = piece.getPosition();

                    //check which player
                    if(piece.Player1 == player1) //if it matches the player who did the turn...
                    {
                        //check all around and add one to node score for each consecutive piece
                        PositionsAroundPieces = connectFourCommands.FindPiecesAroundPosition(pos,player1,0);
                        NodeScore += PositionsAroundPieces.Count;
                    }
                    else
                    {
                        //check all around and minus one for each consecutive piece
                        PositionsAroundPieces = connectFourCommands.FindPiecesAroundPosition(pos, !player1, 0);
                        NodeScore -= PositionsAroundPieces.Count;
                    }
                }       
                
            }
        }
    }
}
