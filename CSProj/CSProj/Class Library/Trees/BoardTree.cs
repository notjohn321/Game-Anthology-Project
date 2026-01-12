using CSProj.Class_Library.Game.UserControls;
using CSProj.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace CSProj.Class_Library.Trees
{
    public class BoardTree
    {
        private MainWindow main = (MainWindow)Application.Current.MainWindow;
        private object[,] gridData {  get; set; }

        //will contain the nodes
        List<Node> MoveTree = new List<Node>();

        public void GenerateTree()
        {
            MoveTree.Clear();
            //set gridData
            gridData = main.gameController.currentGrid.returnGridData();

            //root node
            Node rootNode = new Node();
            rootNode.BackwardPointer = -1;
            rootNode.ForewardsPointer = 1;
            rootNode.movedPiece = null;
            rootNode.movedSpace = null;
            rootNode.gridData = main.gameController.currentGrid.returnGridData();

            MoveTree.Add(rootNode);

            //this is depth of 0 aka just the checkers move
            //go through each piece
            foreach(object piece in gridData)
            {
                //make sure that the piece is a checkers piece
                if(piece.GetType() == typeof(CheckersPiece))
                {
                    //cast to CheckersPiece
                    CheckersPiece ch_piece = (CheckersPiece)piece;

                    //make sure it's the players piece
                    if (!ch_piece.Player1)
                    {
                        //check if there are any moves
                        ch_piece.FindValidMoves(0,ch_piece.getPosition());

                        //go through each valid move
                        foreach (GridSpace Move in ch_piece.GetValidMoves())
                        {
                            //carry out the move virtually & get the grid data from that
                            object[,] newGridData = VirtualMove(gridData, ch_piece, Move);

                            //make a node from the existing data
                            Node newNode = new Node();
                            newNode.gridData = newGridData;
                            newNode.BackwardPointer = 0;
                            newNode.movedPiece = ch_piece;
                            newNode.movedSpace = Move;

                            //sets the score of the node
                            newNode.TurnIntoScore();

                            //add to the list
                            MoveTree.Add(newNode);
                        }
                        ch_piece.ClearValidMoves();
                    }


                }
            }


        }

        //carries out a move virtually and returns the gridData for that move
        public object[,] VirtualMove(object[,] gridData, CheckersPiece pieceToMove, GridSpace spaceToMove)
        {
            // --------------------------- REMOVE PIECE ---------------------
            //get position of this piece
            int thisPosY = spaceToMove.getPosition()[1];
            int thisPosX = spaceToMove.getPosition()[0];

            //get position of selectedpiece
            int swapPosY = pieceToMove.getPosition()[1];
            int swapPosX = pieceToMove.getPosition()[0];

            //midpoint positions
            int newPosX = 0;
            int newPosY = 0;

            //check if there is a remainder when finding the midpoint, if there is, then its not a hop over a piece.
            if ((thisPosX + swapPosX) % 2 == 0 && (thisPosY + swapPosY) % 2 == 0)
            {
                newPosX = (thisPosX + swapPosX) / 2;
                newPosY = (thisPosY + swapPosY) / 2;

                GridSpace thisSpace = (GridSpace)gridData[thisPosY, thisPosX];

                if (thisSpace.White) // if the grid space is white
                {
                    GridSpace piece = new GridSpace("Images/Checkers/GridWhite.png", true, false);
                    piece.setPosition(new int[] { newPosX, newPosY });

                    gridData[newPosY, newPosX] = piece;

                }
                else
                {
                    GridSpace piece = new GridSpace("Images/Checkers/GridBlack.png", false, false);
                    piece.setPosition(new int[] { newPosX, newPosY });

                    gridData[newPosY, newPosX] = piece;

                }
            }

            // ------------------------- MOVE PIECE -------------------------


            //set their positions to the new positions of the swap
            spaceToMove.setPosition(new int[] { swapPosX, swapPosY });
            pieceToMove.setPosition(new int[] { thisPosX, thisPosY });


            //if they are at the end of the board, promote the piece
            //if player 1 & at the top of board
            if (pieceToMove.Player1 && thisPosY == 0)
            {
                //using gameController since thats a by-reference variable
                pieceToMove.Promoted = true;

            }
            
            //update GridData with the new pieces
            gridData[thisPosY, thisPosX] = pieceToMove;
            gridData[swapPosY, swapPosX] = spaceToMove;

            //return the finalized grid data
            return gridData;



        }

        public void CarryOutBestMove()
        {
            
            int topScore = -9999999;
            CheckersPiece BestPiece = null;
            GridSpace MoveSpace = null;

            //go through each node
            foreach (Node node in MoveTree)
            {
                //avoid root node
                if (node.movedPiece != null)
                {
                    //find the best pieces
                    if (node.NodeScore > topScore)
                    {
                        topScore = node.NodeScore;
                        BestPiece = node.movedPiece;
                        MoveSpace = node.movedSpace;
                    }
                }
                
            }
           
            //set the checkers piece that is moving
            main.gameController.setSelectedCheckersPiece(BestPiece);

            //find which gridspace the piece clicked
            BestPiece.FindValidMoves(0, BestPiece.getPosition());

            List<GridSpace> validMoves = BestPiece.GetValidMoves();
            //compare till found
            foreach (GridSpace moves in validMoves.ToList())
            {
                if (moves.getPosition() == MoveSpace.getPosition())
                {
                    moves.ClickedPieceAI();
                }
            }

        }
    }
}
