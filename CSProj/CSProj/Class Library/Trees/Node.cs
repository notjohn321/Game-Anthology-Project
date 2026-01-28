using CSProj.Class_Library.Game.UserControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSProj.Class_Library.Trees
{
    public class Node
    {
        //stores the forwards and backwards pointers
        public int BackwardPointer {  get; set; }
        public List<int> ForewardsPointer = new List<int>();
        
        //determines which depth it's at.
        public int DepthOfNode {  get; set; }
        //score of the node
        public int NodeScore { get; set; } = 0;


        //also stores the griddata
        public object[,] gridData {  get; set; }

        //stores the moves piece and the space it moved to
        public CheckersPiece movedPiece { get; set; }
        public GridSpace movedSpace { get; set; }


        //this function turns a given gridData into an integer score for the AI to interpret
        public void TurnIntoScore()
        {
            //piece taking will be handled in the tree via the use of getNumberOfPieces
            //piece promotion will be dealt with in a similar manner

            //iterate through pieces
            foreach(var piece in gridData)
            {
                //make sure it's a checkers piece
                if (piece.GetType() == typeof(CheckersPiece))
                {
                    //cast the piece
                    CheckersPiece ch_piece = (CheckersPiece)piece;


                    //-------does this move move your piece towards the center of the board?        

                    //get the position of the piece
                    int[] position = ch_piece.getPosition();

                    //compare with good positions for the piece
                    if (position[0] == 2 && position[1] == 3)
                    {
                        NodeScore += 15;
                    }
                    else if (position[0] == 3 && position[1] == 3)
                    {
                        NodeScore += 15;
                    }
                    else if (position[0] == 2 && position[1] == 4)
                    {
                        NodeScore += 20;
                    }
                    else if (position[0] == 3 && position[1] == 4)
                    {
                        NodeScore += 20;
                    }
                    else
                    {
                        NodeScore -= 20;
                    }


                    //-----------------does it allow for YOUR piece to be taken?                            

                    //check certain corners to see if they can take
                    //top left corner
                    if (!(position[1] - 1 < 0 || position[1] - 1 > 7 || position[0] - 1 < 0 || position[0] - 1 > 7))
                    {
                        if (gridData[position[1] - 1, position[0] - 1].GetType() == typeof(CheckersPiece))
                        {
                            CheckersPiece comparisonPiece = (CheckersPiece)gridData[position[1] - 1, position[0] - 1];

                            //check if it's an enemy
                            if (comparisonPiece.Player1)
                            {
                                //check if they have > 1 valid moves
                                comparisonPiece.FindValidMoves(0, comparisonPiece.getPosition());

                                if (comparisonPiece.GetValidMoves().Count() > 1)
                                {
                                    //this means that they can most likely take your piece
                                    NodeScore -= 25;
                                }
                            }

                            //clear to fix visual bug
                            comparisonPiece.ClearValidMoves();

                        }
                    }

                    //top right corner
                    if (!(position[1] - 1 < 0 || position[1] - 1 > 7 || position[0] + 1 < 0 || position[0] + 1 > 7))
                    {
                        if (gridData[position[1] - 1, position[0] + 1].GetType() == typeof(CheckersPiece))
                        {
                            CheckersPiece comparisonPiece = (CheckersPiece)gridData[position[1] - 1, position[0] + 1];

                            //check if it's an enemy
                            if (comparisonPiece.Player1)
                            {
                                //check if they have > 1 valid moves
                                comparisonPiece.FindValidMoves(0, comparisonPiece.getPosition());

                                if (comparisonPiece.GetValidMoves().Count() > 1)
                                {
                                    //this means that they can most likely take your piece
                                    NodeScore -= 25;
                                }
                            }

                            //clear to fix visual bug
                            comparisonPiece.ClearValidMoves();

                        }
                    }

                    //bottom left corner
                    if (!(position[1] + 1 < 0 || position[1] + 1 > 7 || position[0] - 1 < 0 || position[0] - 1 > 7))
                    {
                        if (gridData[position[1] + 1, position[0] - 1].GetType() == typeof(CheckersPiece))
                        {
                            CheckersPiece comparisonPiece = (CheckersPiece)gridData[position[1] + 1, position[0] - 1];

                            //check if it's an enemy
                            if (comparisonPiece.Player1)
                            {
                                //check if they have > 1 valid moves
                                comparisonPiece.FindValidMoves(0, comparisonPiece.getPosition());

                                if (comparisonPiece.GetValidMoves().Count() > 1)
                                {
                                    //this means that they can most likely take your piece
                                    NodeScore -= 25;
                                }
                            }

                            //clear to fix visual bug
                            comparisonPiece.ClearValidMoves();

                        }
                    }

                    //bottom right corner
                    if (!(position[1] + 1 < 0 || position[1] + 1 > 7 || position[0] + 1 < 0 || position[0] + 1 > 7))
                    {
                        if (gridData[position[1] + 1, position[0] + 1].GetType() == typeof(CheckersPiece))
                        {
                            CheckersPiece comparisonPiece = (CheckersPiece)gridData[position[1] + 1, position[0] + 1];

                            //check if it's an enemy
                            if (comparisonPiece.Player1)
                            {
                                //check if they have > 1 valid moves
                                comparisonPiece.FindValidMoves(0, comparisonPiece.getPosition());

                                if (comparisonPiece.GetValidMoves().Count() > 1)
                                {
                                    //this means that they can most likely take your piece
                                    NodeScore -= 25;
                                }
                            }

                            //clear to fix visual bug
                            comparisonPiece.ClearValidMoves();

                        }
                    }

                }
            }

            //------------are there any remaining player 1 pieces?                            
            if (getNumberOfPieces()[0] == 0)
            {
                NodeScore += 9999;
            }
            
        }
        
        //returns number of pieces
        public int[] getNumberOfPieces()
        {
            //return array
            int[] pieces = new int[4];
            pieces[0] = 0;      //p1
            pieces[1] = 0;      //p1 promoted
            pieces[2] = 0;      //p2
            pieces[3] = 0;      //p2 promoted

            //iterate through each piece
            foreach(var piece in gridData)
            {
                //see if it's a checkers piece
                if(piece.GetType() == typeof(CheckersPiece))
                {
                    //cast that piece
                    CheckersPiece ch_piece = (CheckersPiece)piece;

                    //add to counters
                    if (ch_piece.Player1)
                    {
                        pieces[0]++;

                        if (ch_piece.Promoted)
                        {
                            pieces[1]++;
                        }
                    }
                    else
                    {
                        pieces[2]++;

                        if (ch_piece.Promoted)
                        {
                            pieces[3]++;
                        }
                    }
                    

                }
            }

            return pieces;
        }

    }
}
