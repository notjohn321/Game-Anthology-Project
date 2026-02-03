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
        public void TurnIntoScore(int tactic)
        {
            //set up all the different tactics possible
            int[][] scoreModifiers = new int[3][];
            scoreModifiers[0] = new int[9] { 15, 15, 20, 20, 15, 25, 25, 25, 25 }; //normal
            scoreModifiers[1] = new int[9] { 20, 20, 10, 10, 5, 5, 5, 5, 5 };      //aggresive
            scoreModifiers[2] = new int[9] { 10, 10, 20, 20, 10, 35, 35, 35, 35 };  //defensive

            //set the scores
            int[] tacticChosenScores = new int[9];
            tacticChosenScores = scoreModifiers[tactic];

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
                        NodeScore += tacticChosenScores[0];  //15
                    }
                    else if (position[0] == 3 && position[1] == 3)
                    {
                        NodeScore += tacticChosenScores[1];  //15
                    }
                    else if (position[0] == 2 && position[1] == 4)
                    {
                        NodeScore += tacticChosenScores[2];  //20
                    }
                    else if (position[0] == 3 && position[1] == 4)
                    {
                        NodeScore += tacticChosenScores[3];  //20
                    }
                    else
                    {
                        NodeScore -= tacticChosenScores[4];  //20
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
                            if (comparisonPiece.Player1 != ch_piece.Player1)
                            {
                                NodeScore -= tacticChosenScores[5];  //25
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
                            if (comparisonPiece.Player1 != ch_piece.Player1)
                            {
                                NodeScore -= tacticChosenScores[6];  //25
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
                            if (comparisonPiece.Player1 != ch_piece.Player1)
                            {
                                NodeScore -= tacticChosenScores[7];  //25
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
                            if (comparisonPiece.Player1 != ch_piece.Player1)
                            {
                                NodeScore -= tacticChosenScores[8];  //25
                            }

                            //clear to fix visual bug
                            comparisonPiece.ClearValidMoves();

                        }
                    }

                }
            }

            //------------are there any remaining player 1 pieces?                            
            if (getNumberOfPieces()[0] == 0 && getNumberOfPieces()[1] == 0)
            {
                NodeScore += 999999999;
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
