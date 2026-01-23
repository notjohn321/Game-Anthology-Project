using CSProj.Class_Library.Game.UserControls;
using CSProj.Views;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Security;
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
            rootNode.movedPiece = null;
            rootNode.movedSpace = null;
            rootNode.gridData = gridData;

            MoveTree.Add(rootNode);

            //this is depth of 0 aka just the AI's move
            CreateNodes(gridData, false, 0, 1);

            //for each new node made, add a list of new moves from that
            foreach(int pointerToNode in rootNode.ForewardsPointer.ToList())
            {
                PredictPlayerMoves(pointerToNode);
            }

            Console.WriteLine("check MOVETREE");

        }

        public void CreateNodes(object[,] gridData, bool Player1, int BackwardsPointer, int alphaArraySize)
        {
            //'n' number of lowest scores depending on difficulty
            int[] alpha = new int[alphaArraySize];

            //index of node corresponding to lowest score
            int[] alphaIndex = new int[alphaArraySize];   
                
            //go through each piece
            foreach (object piece in gridData)
            {
                //make sure that the piece is a checkers piece
                if (piece.GetType() == typeof(CheckersPiece))
                {
                    //cast to CheckersPiece
                    CheckersPiece ch_piece = (CheckersPiece)piece;

                    //make sure it's the players piece
                    if (ch_piece.Player1 == Player1)
                    {
                        //get the start position of the piece
                        int[] startPos = ch_piece.getPosition();

                        //check if there are any moves
                        ch_piece.FindValidMoves(0, startPos);

                        //go through each valid move
                        foreach (GridSpace Move in ch_piece.GetValidMoves().ToList())
                        {
                            // ----------------- INITIAL SCORE FINDER ---------------

                            //undo the move that just occured
                            ch_piece.setPosition(startPos);

                            //make a node from the existing data
                            Node newNode = new Node();
                            newNode.BackwardPointer = BackwardsPointer;
                            newNode.movedPiece = ch_piece;
                            newNode.movedSpace = Move;

                            //carry out the move virtually & get the grid data from that
                            object[,] newGridData = VirtualMove(MoveTree[BackwardsPointer].gridData, ch_piece, Move);
                            //update that in the NewNode
                            newNode.gridData = newGridData;


                            //sets the score of the node
                            newNode.TurnIntoScore();

                            //-----------PIECE COMPARISON CHECKS ---------------
                            int[] piecesOfNodeBefore = MoveTree[newNode.BackwardPointer].getNumberOfPieces();
                            int[] piecesOfCurrentNode = newNode.getNumberOfPieces();


                            //index 0 is player 1 pieces
                            if (piecesOfNodeBefore[0] > piecesOfCurrentNode[0])
                            {
                                newNode.NodeScore += 75;
                            }
                            //index 1 is player 1 promoted pieces
                            if (piecesOfNodeBefore[1] > piecesOfCurrentNode[1])
                            {
                                newNode.NodeScore += 70;
                            }
                            else
                            {
                                newNode.NodeScore -= 20;
                            }
                            //index 2 is player 2 pieces
                            if (piecesOfNodeBefore[2] < piecesOfCurrentNode[2])
                            {
                                newNode.NodeScore -= 35;
                            }
                            //index 3 is player 2 promoted pieces
                            if (piecesOfNodeBefore[3] > piecesOfCurrentNode[3])
                            {
                                newNode.NodeScore -= 35;
                            }
                            else
                            {
                                newNode.NodeScore += 75;
                            }

                            //add to the list
                            MoveTree.Add(newNode);

                            
                        }
                        ch_piece.ClearValidMoves();
                    }


                }
            }

            //find out whether there's enough moves to result in alpha removal
            if(MoveTree.Count - 1 <= alphaArraySize)
            {
                //add forwards pointers for each move
                for (int i = 0; i < MoveTree.Count; i++)
                {
                    //make sure we're looking at the right moves
                    if (MoveTree[i].BackwardPointer == BackwardsPointer)
                    {
                        //add that as a forwards pointer
                        MoveTree[BackwardsPointer].ForewardsPointer.Add(i);
                    }
                }

                //return out
                return;
            }

            //populate alpha with high
            for(int i = 0; i <alpha.Length; i++)
            {
                alpha[i] = 9999;
            }

            bool ShouldSkip = false;

            //get rid of the worst moves
            for(int i = 0; i < alpha.Length; i++)
            {
                ShouldSkip = false;
                //go through moves array
                for(int j = 0; j < MoveTree.Count; j++)
                {
                    //if the current node's value is less than one of the ones in the alpha array then replace it.
                    if(MoveTree[j].NodeScore < alpha[i])
                    {
                        ShouldSkip = false;
                        //make sure its the right moves
                        if (MoveTree[j].BackwardPointer == BackwardsPointer)
                        {
                            //make sure you're not adding the same move in as previous
                            foreach(int index in alphaIndex)
                            {
                                if(index == j)
                                {
                                    ShouldSkip = true;        
                                }
                            }

                            if (!ShouldSkip)
                            {
                                alpha[i] = MoveTree[j].NodeScore;
                                alphaIndex[i] = j;
                            }
                            
                        }

                    }
                }
            }

            //remove move from movetree
            //iterate through all the 'bad' indexes
            for (int i = 0; i < alphaIndex.Length; i++)
            {
                //due to the indexes shifting we must remove a multiple of 'i' from each index in alpha index
                //make sure it wont result in a -ve
                if(alphaIndex[i] - i > 0)
                {
                    MoveTree.RemoveAt(alphaIndex[i] - i);
                }

            }

            //add forwards pointers for each move
            for (int i = 0; i < MoveTree.Count; i++)
            {
                //make sure we're looking at the right moves
                if (MoveTree[i].BackwardPointer == BackwardsPointer)
                {
                    //add that as a forwards pointer
                    MoveTree[BackwardsPointer].ForewardsPointer.Add(i);
                }
            }

        }

        //carries out a move virtually and returns the gridData for that move
        public object[,] VirtualMove(object[,] gridData, CheckersPiece pieceToMove, GridSpace spaceToMove)
        {
            // ----------------------- GETTING PIECE INFO ------------------------
            //get position of the space
            int spacePosY = spaceToMove.getPosition()[1];
            int spacePosX = spaceToMove.getPosition()[0];

            //get position of checkers piece
            int CheckersPosY = pieceToMove.getPosition()[1];
            int CheckersPosX = pieceToMove.getPosition()[0];

            //midpoint positions
            int RemovePosX = 0;
            int RemovePosY = 0;

            //check if there is a remainder when finding the midpoint, if there is, then its not hopping over a piece.
            if ((spacePosY + CheckersPosY) % 2 == 0 && (spacePosX + CheckersPosX) % 2 == 0)
            {
                RemovePosX = (spacePosX + CheckersPosX) / 2;
                RemovePosY = (spacePosY + CheckersPosY) / 2;
            }



            // ------------------------- MAKE NEW GRID DATA-------------------------

            object[,] newGridData = new object[8,8];

            for(int y = 0; y < 8; y++)
            {
                for(int x = 0; x < 8; x++)
                {
                    //check if the x and y positions match the checkers pieces current position
                    if (y == CheckersPosY && x == CheckersPosX)
                    {
                        newGridData[y, x] = spaceToMove;
                    }
                    //check if the x and y positions match the empty space's current position
                    else if (y == spacePosY && x == spacePosX)
                    {
                        newGridData[y, x] = pieceToMove;
                    }
                    //check if the x and y positions match the position to remove the current piece
                    else if (y == RemovePosY && x == RemovePosX && RemovePosY != 0 && RemovePosX != 0)
                    {
                        //make a new space
                        GridSpace piece = new GridSpace("Images/Checkers/GridWhite.png", true, false);
                        int[] newSpacePos = { RemovePosX, RemovePosY };
                        piece.setPosition(newSpacePos);

                        newGridData[y,x] = piece;
                    }
                    //otherwise, just copy from griddata
                    else
                    {
                        newGridData[y,x] = gridData[y,x];
                    }
                }
            }


            return newGridData;

        }

        public void PredictPlayerMoves(int parentNodePointer)
        {
            Node node = MoveTree[parentNodePointer];
            
            //take the grid data from the node
            object[,] gridData = node.gridData;

            //make nodes for all the possible moves of the player
            CreateNodes(gridData, true, parentNodePointer,1);



            
        }
        public void CarryOutBestMove()
        {
            
            int topScore = -999999999;
            CheckersPiece BestPiece = null;
            GridSpace MoveSpace = null;

            int currentScore = 0;
            int NodesTraversed = 0;

            bool EndNode = false;

            int testcounter = 0;

            //this updates the scores to be averages of the moves to figure out which one is the best    
            //start backwards
            for(int i = MoveTree.Count-1; i > 0; i--)
            {
                Node currentNode = MoveTree[i];
                NodesTraversed = 0;
                currentScore = 0;

                //do until you're at the root node
                do
                {
                    testcounter++;

                    currentScore += currentNode.NodeScore;
                    NodesTraversed++;

                    //if you're at the end node
                    if (MoveTree[currentNode.BackwardPointer].BackwardPointer == -1)
                    {
                        //stop the loop
                        EndNode = true;
                        //set its score to the average of that branch
                        int averageScore = currentScore / NodesTraversed;

                        //add that score to the node just above the root node
                        currentNode.NodeScore += averageScore;

                        
                    }

                    currentNode = MoveTree[currentNode.BackwardPointer];
                    
                    if (testcounter == 90)
                    {
                        EndNode = true;
                    }

                } while (!EndNode);
            }
            
            //find the best node and carry out that move
            foreach(Node node in MoveTree)
            {
                //make sure we're on the first layer of nodes
                if(node.BackwardPointer == 0)
                {
                    if(node.NodeScore > topScore)
                    {
                        //set top values
                        topScore = node.NodeScore;
                        BestPiece = node.movedPiece;
                        MoveSpace = node.movedSpace;
                    }
                }
            }

            //select the piece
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
