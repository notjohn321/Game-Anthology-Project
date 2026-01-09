using CSProj.Class_Library.Game.UserControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace CSProj.Class_Library.AI
{
    public class CheckersOpponent()
    {
        private MainWindow main = (MainWindow)Application.Current.MainWindow;

        public void MovePiece()
        {
            //TESTING PURPOSES
            //get griddata
            object[,] gridData = main.gameController.currentGrid.returnGridData();
            int i = 0;
            foreach (object piece in gridData)
            {
                if (i == 0) 
                {
                    //find a piece
                    if (piece.GetType() == typeof(CheckersPiece))
                    {

                        CheckersPiece currentPiece = (CheckersPiece)piece;

                        //check if its their piece
                        if (currentPiece.Player1 == main.gameController.ReturnIfPlayer1Turn())
                        {
                            //get its position
                            int[] pos = new int[2];
                            pos[0] = currentPiece.getPosition()[0];
                            pos[1] = currentPiece.getPosition()[1];

                           
                            currentPiece.FindValidMoves(0, pos);

                            //check if it has valid moves
                            if (currentPiece.GetValidMoves().Count != 0)
                            {
                                //set the valid moves in GC
                                main.gameController.setValidMoves(currentPiece.GetValidMoves());

                                //select the current piece
                                main.gameController.setSelectedCheckersPiece(currentPiece);

                                //move that piece to the first valid move it can go into
                                GridSpace movableSpace = main.gameController.getValidMoves()[0];

                                movableSpace.ClickedPieceAI();
                                

                               
                                i++;
                            }



                        }
                    }
                }

                
            }
        }
    }

    //each game variable has its own score attatched to it
    //this will then be used to give each board a Score
    //this score will be used to determine which board / move to go with
    //after that, the bot will try and predict the players next move
    //then it will do number 2 onwards until its depth is reached and the best moves have been picked
    //we using search trees
    //alpha beta pruning

    //i could potentially try using a simplified griddata with only numbers, that would make comparisons and scoring really easy

    

}
