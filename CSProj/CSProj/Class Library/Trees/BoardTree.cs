using CSProj.Class_Library.Game.UserControls;
using CSProj.Views;
using Microsoft.Xaml.Behaviors.Layout;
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
        private MainWindow main => (MainWindow)Application.Current.MainWindow;
        private object[,] gridData { get; set; }

        //will contain the nodes
        List<Node> MoveTree = new List<Node>();

        public async void GenerateTree(int AI_DIFFICULTY)
        {
            MoveTree.Clear();

            gridData = main.gameController.currentGrid.returnGridData();


            //root node
            Node rootNode = new Node();
            rootNode.BackwardPointer = -1;
            rootNode.DepthOfNode = -1;
            rootNode.movedPiece = null;
            rootNode.movedSpace = null;
            rootNode.gridData = gridData;

            MoveTree.Add(rootNode);


            //VERY HIGH DIFFICULTY CHECK TO DETERMINE AI SCORING
            if (AI_DIFFICULTY > 4)
            {


            }


            //this is depth of 0 aka just the AI's move
            CreateNodes(gridData, false, 0, 0);
            //-------------------------------------------------VERY EASY DEPTH ENDS HERE


            //predict player
            if (AI_DIFFICULTY > 0)
            {
                for (int i = 0; i < MoveTree.Count; i++)
                {
                    Node node = MoveTree[i];

                    if (node.DepthOfNode == 0)
                    {
                        //predict moves from that node
                        CreateNodes(node.gridData, true, i, 1);
                    }
                }
            }
            //-------------------------------------------------EASY DEPTH ENDS HERE



            //AI move
            if (AI_DIFFICULTY > 1)
            {
                //go through each move that has a depth of 1
                for (int i = 0; i < MoveTree.Count; i++)
                {
                    Node node = MoveTree[i];

                    if (node.DepthOfNode == 1)
                    {
                        //make nodes for that node
                        CreateNodes(node.gridData, false, i, 2);
                    }
                }
            }

            //-------------------------------------------------MEDIUM DEPTH ENDS HERE

            //player move
            if (AI_DIFFICULTY > 2)
            {
                //go through each move that has a depth of 2
                for (int i = 0; i < MoveTree.Count; i++)
                {
                    Node node = MoveTree[i];

                    if (node.DepthOfNode == 2)
                    {
                        CreateNodes(node.gridData, true, i, 3);
                    }
                }
            }


            Console.WriteLine("");
            //-------------------------------------------------HARD DEPTH ENDS HERE
            if (AI_DIFFICULTY > 3)
            {
                //go through each move that has a depth of 3
                for (int i = 0; i < MoveTree.Count; i++)
                {
                    Node node = MoveTree[i];

                    if (node.DepthOfNode == 3)
                    {
                        CreateNodes(node.gridData, false, i, 4);
                    }
                }
            }
            //-------------------------------------------------DIFFICULT DEPTH ENDS HERE
<<<<<<< HEAD

=======
            if(AI_DIFFICULTY > 4)
            {
                //go through each move that has a depth of 2
                for (int i = 0; i < MoveTree.Count; i++)
                {
                    Node node = MoveTree[i];

                    if (node.DepthOfNode == 4)
                    {
                        CreateNodes(node.gridData, true, i, 5);
                    }
                }
            }
            //-------------------------------------------------VERY DIFFICULT DEPTH ENDS HERE
>>>>>>> parent of 3608648 (fix this bs)




        }

        public void CreateNodes(object[,] gridData, bool Player1, int BackwardsPointer, int Depth)
        {
<<<<<<< HEAD
            int newNodesAdded = 0;
            int[] scoresOfRemovedNodes = { -99999, -99999, -99999, -99999 };
            Node[] NodesToRemove = new Node[4];

=======
           
>>>>>>> parent of e21998b (add paralellism next)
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
                        ch_piece.FindValidMoves(0, startPos, simulateOnly: true, gridData);
                        List<GridSpace> validMoves = ch_piece.GetValidMoves();

                        //go through each valid move
                        foreach (GridSpace Move in validMoves.ToList())
                        {
                            // ----------------- INITIAL SCORE FINDER ---------------

                            //undo the move that just occured
                            //ch_piece.setPosition(startPos);

                            //make a node from the existing data
                            Node newNode = new Node();
                            newNode.BackwardPointer = BackwardsPointer;
                            newNode.movedPiece = ch_piece;
                            newNode.movedSpace = Move;
                            newNode.DepthOfNode = Depth;

                            //carry out the move virtually & get the grid data from that
                            object[,] newGridData = VirtualMove(MoveTree[BackwardsPointer].gridData, ch_piece, Move);
                            //update that in the NewNode
                            newNode.gridData = newGridData;


                            //sets the score of the node
                            newNode.TurnIntoScore();

                            if (Player1)
                            {
                                newNode.NodeScore *= -1;
                            }

                            //-----------PIECE COMPARISON CHECKS ---------------
                            int[] piecesOfNodeBefore = MoveTree[newNode.BackwardPointer].getNumberOfPieces();
                            int[] piecesOfCurrentNode = newNode.getNumberOfPieces();


                            //index 0 is player 1 pieces
                            if (piecesOfNodeBefore[0] > piecesOfCurrentNode[0])
                            {
                                newNode.NodeScore += 95;
                            }
                            //index 1 is player 1 promoted pieces
                            if (piecesOfNodeBefore[1] > piecesOfCurrentNode[1])
                            {
                                newNode.NodeScore += 125;
                            }
                            else
                            {
                                newNode.NodeScore -= 50;
                            }
                            //index 2 is player 2 pieces
                            if (piecesOfNodeBefore[2] < piecesOfCurrentNode[2])
                            {
                                newNode.NodeScore -= 55;
                            }
                            //index 3 is player 2 promoted pieces
                            if (piecesOfNodeBefore[3] > piecesOfCurrentNode[3])
                            {
                                newNode.NodeScore -= 125;
                            }
                            else
                            {
                                newNode.NodeScore += 15;
                            }


                            //add to move tree
                            MoveTree.Add(newNode);
<<<<<<< HEAD


                            newNodesAdded++;
=======
>>>>>>> parent of e21998b (add paralellism next)


                        }
                        ch_piece.ClearValidMoves();
                    }


                }
            }

<<<<<<< HEAD
            //-----------get rid of the two worst moves
            bool addedNode = false;

            //make sure its at a high level
            if (Depth >= 4)
            {
                //make sure there's enough moves to remove
                if (newNodesAdded > 4)
                {
                    //find the two worst moves by iterating through the list
                    foreach (Node move in MoveTree)
                    {
                        //check the correct moves
                        if (move.BackwardPointer == BackwardsPointer)
                        {
                            addedNode = false;
                            for (int i = 0; i < scoresOfRemovedNodes.Length; i++)
                            {
                                //check if an item was added already
                                if (!addedNode)
                                {
                                    //check if the score is lower
                                    if (move.NodeScore < scoresOfRemovedNodes[i])
                                    {
                                        //check if the spot is empty
                                        if (NodesToRemove[i].gridData == null)
                                        {
                                            //add to the relevant lists
                                            NodesToRemove[i] = move;
                                            scoresOfRemovedNodes[i] = move.NodeScore;
                                            addedNode = true;
                                        }
                                        else if (NodesToRemove[i].gridData != move.gridData) //check to make sure they're different moves
                                        {
                                            //add to the relevant lists
                                            NodesToRemove[i] = move;
                                            scoresOfRemovedNodes[i] = move.NodeScore;
                                            addedNode = true;
                                        }

                                    }
                                }

                            }
                        }
                    }

                    //remove worst nodes
                    foreach (Node node in MoveTree)
                    {
                        foreach (Node nodeToRemove in NodesToRemove)
                        {
                            if (nodeToRemove == null)
                            {
                                continue;
                            }
                            //make sure they match
                            if (node.gridData == nodeToRemove.gridData)
                            {
                                MoveTree.Remove(node);
                            }
                        }
                    }

                }
            }



=======
>>>>>>> parent of e21998b (add paralellism next)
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

            object[,] newGridData = new object[8, 8];

            for (int y = 0; y < 8; y++)
            {
                for (int x = 0; x < 8; x++)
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

                        newGridData[y, x] = piece;
                    }
                    //otherwise, just copy from griddata
                    else
                    {
                        newGridData[y, x] = gridData[y, x];
                    }
                }
            }


            return newGridData;

        }

        public void PredictPlayerMoves(int parentNodePointer, int Depth)
        {
            Node node = MoveTree[parentNodePointer];

            //take the grid data from the node
            object[,] gridData = node.gridData;

            //make nodes for all the possible moves of the player
            CreateNodes(gridData, true, parentNodePointer, Depth);




        }
        public void CarryOutBestMove(int AI_DIFFICULTY)
        {

            int topScore = -999999999;
            int currentScore = 0;
            int NodesTraversed = 0;

            bool EndNode = false;

            CheckersPiece BestPiece = null;
            GridSpace MoveSpace = null;
            Random r = new Random();

            List<Node> AIMoveList = new List<Node>();

            //difficulty biases
            float[] difficultyBias =
            {
                0.0f,    //really easy
                0.15f,    //easy
                0.35f,   //medium
                0.55f,   //hard
                0.75f,   //difficult
                1.0f     //really difficult
            };

            //find the bias we'll be using
            float bias = difficultyBias[AI_DIFFICULTY];

            //this updates the scores to be averages of the moves to figure out which one is the best    
            //start backwards
            for (int i = MoveTree.Count - 1; i > 0; i--)
            {
                EndNode = false;
                Node currentNode = MoveTree[i];
                NodesTraversed = 0;
                currentScore = 0;

                //do until you're at the root node
                do
                {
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


                } while (!EndNode);
            }

            //make a list of all the first movement nodes
            foreach (Node node in MoveTree)
            {
                //make sure you're looking at depth 0
                if (node.BackwardPointer == 0)
                {
                    //add to AI move list
                    AIMoveList.Add(node);
                }
            }

            //sort them by score, with best move being at index 0 
            AIMoveList = InsertionSortList(AIMoveList);


            //finds the value from the bias
            float value = MathF.Pow(r.NextSingle(), (1.0f + bias) * 4.0f);

            //converts to int
            int indexOfMove = (int)(value * AIMoveList.Count);

            //set moved pieces
            BestPiece = AIMoveList[indexOfMove].movedPiece;
            MoveSpace = AIMoveList[indexOfMove].movedSpace;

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

        private List<Node> InsertionSortList(List<Node> nodeList)
        {
            //starts at 0 and goes right
            for (int i = 0; i < nodeList.Count - 1; i++)
            {
                //starts at right and goes left
                for (int j = i + 1; j > 0; j--)
                {
                    //swap if the element at j-1 is < element at j
                    if (nodeList[j - 1].NodeScore < nodeList[j].NodeScore)
                    {
                        Node temp = nodeList[j - 1];
                        nodeList[j - 1] = nodeList[j];
                        nodeList[j] = temp;
                    }
                }
            }
            return nodeList;
        }


    }
}
