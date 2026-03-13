using CSProj.Class_Library.Game;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace CSProj.Class_Library.Trees.Connect_Four
{
    public class ConnectFourBoardTree
    {
        private MainWindow main = (MainWindow)Application.Current.MainWindow;
        private ConnectFourCommands connectFourCommands = new ConnectFourCommands();
        private object[,] gridData { get; set; }

        //will contain the nodes
        List<ConnectFourNode> MoveTree = new List<ConnectFourNode>();

        //used to manage the async process
        private Thread currentThread { get; set; }

        //starts the async process
        public void GenerateTreeThread()
        {
        }

        public void GenerateTree()
        {
            //pick random time between 0.5 to 1 second
            int milliseconds = 0;

            Random r = new Random();

            milliseconds = r.Next(500, 1000);

            //wait for that amount of time
            Thread.Sleep(milliseconds);

            //clear MoveTree
            MoveTree.Clear();

            //set gridData
            gridData = main.gameController.currentGrid.returnGridData();

            //ROOT NODE
            ConnectFourNode rootNode = new ConnectFourNode();
            rootNode.BackwardPointer = -1;
            rootNode.DepthOfNode = -1;
            rootNode.movedSpace = null;
            rootNode.gridData = gridData;

            MoveTree.Add(rootNode);


            //depth 0 ; AI's move.
            CreateNodes(gridData, false, 0, 0);
            //-------------------------------------------------VERY EASY DEPTH ENDS HERE

            CarryOutBestMove();

        }

        public void CreateNodes(object[,] gridData, bool Player1, int BackwardsPointer, int Depth)
        {

            //find all the avaliable spaces to move in
            List<ConnectFourGridSpace> validMoves = new List<ConnectFourGridSpace>();
            validMoves = connectFourCommands.FindValidMoves(gridData);

            //go through each valid move
            foreach (ConnectFourGridSpace Move in validMoves)
            {
                // ----------------- INITIAL SCORE FINDER -------------

                //make a node from the existing data
                ConnectFourNode newNode = new ConnectFourNode();
                newNode.BackwardPointer = BackwardsPointer;
                newNode.movedSpace = Move;
                newNode.DepthOfNode = Depth;

                //carry out the move virtually and get the gridData from that.
                object[,] newGridData = VirtualMove(MoveTree[BackwardsPointer].gridData, Move, Player1, newNode);


                //update that in the NewNode
                newNode.gridData = newGridData;


                //findNodeTotalScore / wincheck
                FindNodeTotalScore(newNode);

                //add to the list
                MoveTree.Add(newNode);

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

        public object[,] VirtualMove(object[,] gridData, ConnectFourGridSpace columnToAddTo, bool Player1, ConnectFourNode lastNode)
        {
            //new grid data
            object[,] newGridData = new object[6, 7];

            //get the x axis value of the column
            int ColumnXValue = columnToAddTo.getPosition()[0];

            //flag to decide whether to add the new placed peice
            bool PlacePieceFlag = true;

            //Go through grid data and copy over all the pieces
            for (int y = 0; y < 6; y++)
            {
                for (int x = 0; x < 5; x++)
                {
                    //check if the x matches the column that has been added to
                    if (x == ColumnXValue && PlacePieceFlag)
                    {
                        //check if the gridSpace at this position is a checkersPiece
                        if (gridData[y, x].GetType() == typeof(ConnectFourPiece))
                        {
                            int[] newPos = { x, y - 1 };
                            //replace the piece above this with a connect four piece 
                            //make a new piece
                            if (Player1)
                            {
                                ConnectFourPiece piece = new ConnectFourPiece("Images/Connect Four/ConnectFourPlayer1.png", true, false);
                                piece.setPosition(newPos);

                                newGridData[y - 1, x] = piece;

                                //add this new piece to the movedPiece in the node
                                lastNode.movedPiece = piece;
                            }
                            else
                            {
                                ConnectFourPiece piece = new ConnectFourPiece("Images/Connect Four/ConnectFourPlayer2.png", false, false);
                                piece.setPosition(newPos);

                                newGridData[y - 1, x] = piece;

                                //add this new piece to the movedPiece in the node
                                lastNode.movedPiece = piece;


                            }

                            PlacePieceFlag = false;

                        }
                        else
                        {
                            newGridData[y, x] = gridData[y, x];
                        }
                    }
                    else
                    {
                        newGridData[y, x] = gridData[y, x];
                    }
                }
            }

            return newGridData;
        }

        //carries out a virtual wincheck to determine the score
        public void FindNodeTotalScore(ConnectFourNode lastNode)
        {

            //add the last node to the previousMoveList
            main.gameController.AddToPreviousMoves(lastNode.movedPiece);

            //carry out wincheck
            if (main.gameController.ConnectFourWinCheck())
            {
                //check if it's the AIs piece by checking the previous node player bool
                if (lastNode.movedPiece.Player1) //player
                {
                    lastNode.NodeScore -= 99999;
                }
                else                             //AI
                {
                    lastNode.NodeScore += 99999;
                }
            }

            //clear winningConnectFourPieces
            main.gameController.winningConnectFourPieces.Clear();


        }

        public void CarryOutBestMove()
        {
            int topScore = -9999999;
            int currentScore = 0;
            int NodesTraversed = 0;

            bool EndNode = false;

            ConnectFourGridSpace BestSpace = null;
            Random r = new Random();

            List<ConnectFourNode> AIMoveList = new List<ConnectFourNode>();

            //Difficulty stuff go here

            //end here

            //this updates the scores to be averages of the moves to figure out which one is the best    
            //start backwards
            for (int i = MoveTree.Count - 1; i > 0; i--)
            {
                ConnectFourNode currentNode = MoveTree[i];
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

                //make a list of all the first movement nodes
                foreach (ConnectFourNode node in MoveTree)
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

                //bias and value stuff

                //end here



                //play index 0 each time
                int indexOfMove = 0;

                //select best space
                BestSpace = AIMoveList[indexOfMove].movedSpace;

                BestSpace.ClickedPieceAI();

            }
        }

        private List<ConnectFourNode> InsertionSortList(List<ConnectFourNode> nodeList)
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
                        ConnectFourNode temp = nodeList[j - 1];
                        nodeList[j - 1] = nodeList[j];
                        nodeList[j] = temp;
                    }
                }
            }
            return nodeList;
        }


    }
}

