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
        int BackwardPointer {  get; set; }
        int ForewardsPointer { get; set; }

        //also stores the griddata
        object[,] gridData {  get; set; }

        //this function turns a given gridData into an integer score for the AI to interpret
        public int TurnIntoScore()
        {
            int scoreToReturn = 0;

            //things to keep track of
            //-does it allow for a piece to be taken                                 ++   checked
            //-does it allow for YOUR piece to be taken                              --   checked
            //-does it move your piece towards the center of the board or the edge?  +    checked
            //-are your pieces safe                                                  +    checked
            //-does it promote your piece                                            +++  checked
            //-does it allow for the other piece to be promoted                      ---  checked

            //go through each checkers piece
            //click it
            //use valid moves as an indicator to see if it would be a good move or not
            //also use position, if pieces are at a select specific spaces then they lose points. otherwise they gain points


            //piece taking will be handled in the tree via the use of getNumberOfPieces
            //piece promotion will be dealt with in a similar manner

            //-are there any remaining player 1 pieces?                             +++++++
            if (getNumberOfPieces()[0] == 0)
            {
                scoreToReturn += 20;
            }
            
            return 0;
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
