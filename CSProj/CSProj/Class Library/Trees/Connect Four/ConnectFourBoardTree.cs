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
        private ConnectFourCommands connectFourCommands;
        private object[,] gridData { get; set; }
        private int AI_DIFFICULTY;

        //will contain the nodes
        List<ConnectFourNode> MoveTree = new List<ConnectFourNode>();

        //used to manage the async process
        private Thread currentThread { get; set; }

        //starts the async process
        public ConnectFourBoardTree()
        {
            connectFourCommands = new ConnectFourCommands(main);
        }
        public void GenerateTreeThread(int AI_DIFFICULTY)
        {
            Thread newThread = new Thread(() => GenerateTree(AI_DIFFICULTY));
            newThread.SetApartmentState(ApartmentState.STA);

            currentThread = newThread;
            main.gameController.currentTimer.thread = newThread;

            newThread.Start();
        }

        public void GenerateTree(int AI_DIFFICULTY)
        {
            //pick random time between 0.5 to 1 second
            int milliseconds = 0;

            Random r = new Random();

            milliseconds = r.Next(500, 1000);

            //wait for that amount of time
            Thread.Sleep(milliseconds);

            //set the difficulty
            this.AI_DIFFICULTY = AI_DIFFICULTY;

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
            //predict player
            if (AI_DIFFICULTY > 0)
            {
                int bound = MoveTree.Count;
                for (int i = 0; i < bound; i++)
                {
                    ConnectFourNode node = MoveTree[i];

                    if (node.DepthOfNode == 0)
                    {
                        //predict moves from that node
                        CreateNodes(node.gridData, true, i, 1);
                    }
                }
            }
            //-------------------------------------------------EASY DEPTH ENDS HERE

            Console.Write("");

            //AI move
            if (AI_DIFFICULTY > 1)
            {
                int bound = MoveTree.Count;
                //go through each move that has a depth of 1
                for (int i = 0; i < bound; i++)
                {
                    ConnectFourNode node = MoveTree[i];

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
                int bound = MoveTree.Count;
                //go through each move that has a depth of 2
                for (int i = 0; i < bound; i++)
                {
                    ConnectFourNode node = MoveTree[i];

                    if (node.DepthOfNode == 2)
                    {
                        CreateNodes(node.gridData, true, i, 3);

                    }
                }
            }

            //-------------------------------------------------HARD DEPTH ENDS HERE
            if (AI_DIFFICULTY > 3)
            {
                int bound = MoveTree.Count;
                //go through each move that has a depth of 3
                for (int i = 0; i < bound; i++)
                {
                    ConnectFourNode node = MoveTree[i];

                    if (node.DepthOfNode == 3)
                    {
                        CreateNodes(node.gridData, false, i, 4);
                    }
                } 
            }
            //-------------------------------------------------DIFFICULT DEPTH ENDS HERE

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

                //node score initial find
                newNode.TurnIntoScore(Player1);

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

            //copy over each value
            for(int y = 0; y<6; y++)
            {
                for (int x = 0; x < 7; x++)
                {
                    newGridData[y,x] = gridData[y,x];
                }
            }

            //add a piece:
            //variables
            int lastAvaliableSpace = -1;

            //go through the column from top to bottom until you find the last free space
            for (int i = 0; i < 6; i++)
            {
                if (gridData[i, ColumnXValue].GetType() == typeof(ConnectFourGridSpace))
                {
                    //set the index to the positon that is free
                    lastAvaliableSpace = i;
                }
                else
                {
                    //this is done to end the for loop.
                    i = 6;
                }
            }

            //if it is not full, place a piece of the right player type in that spot in gridData and refresh board
            if (Player1) //player 1
            {
                //define a new piece and set its position
                ConnectFourPiece piece = new ConnectFourPiece("Images/Connect Four/ConnectFourPlayer1.png", true, true);
                piece.setPosition(new int[2] { ColumnXValue, lastAvaliableSpace });

                //set that piece in gridData
                newGridData[lastAvaliableSpace, ColumnXValue] = piece;

                //add that piece to the lastNode's movedPiece value.
                lastNode.movedPiece = piece;
            }
            else
            {
                //define a new piece and set its position
                ConnectFourPiece piece = new ConnectFourPiece("Images/Connect Four/ConnectFourPlayer2.png", false, true);
                piece.setPosition(new int[2] { ColumnXValue, lastAvaliableSpace });

                //set that piece in gridData
                newGridData[lastAvaliableSpace, ColumnXValue] = piece;

                //add that piece to the lastNode's movedPiece value.
                lastNode.movedPiece = piece;
            }

            return newGridData;
        }

        //carries out a virtual wincheck to determine the score
        public void FindNodeTotalScore(ConnectFourNode lastNode)
        {

            //add the last node to the previousMoveList
            main.gameController.AddToPreviousMoves(lastNode.movedPiece);

            //carry out wincheck
            if (main.gameController.ConnectFourWinCheck(lastNode.gridData,true))
            {

                //check if it's the AIs piece by checking the previous node player bool
                if (lastNode.movedPiece.Player1) //player
                {
                    lastNode.NodeScore = -999999999;
                }
                else                             //AI
                {
                    lastNode.NodeScore = 999999999;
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

            //difficulty biases
            float[] difficultyBias =
            {
                0.00f,    //really easy
                0.20f,    //easy
                0.50f,   //medium
                0.70f,   //hard
                0.85f,   //difficult
                1.0f     //really difficult
            };

            //find the bias we'll be using
            float bias = difficultyBias[AI_DIFFICULTY];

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

                EndNode = true;
            }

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

            //finds the value from the bias
            float value = (-1 * MathF.Pow((float)Math.E, 0.7f * bias)) + 2;

            //clamp value between 0 and 1
            if (value < 0)
            {
                value = 0;
            }
            else if (value > 1)
            {
                value = 1;
            }

            //converts to int
            int indexOfMove = (int)(value * AIMoveList.Count);

            //clamp value
            if (indexOfMove >= AIMoveList.Count)
            {
                indexOfMove = AIMoveList.Count - 1;
            }
            else if (indexOfMove < 0)
            {
                indexOfMove = 0;
            }


            //select best space
            BestSpace = AIMoveList[indexOfMove].movedSpace;

            BestSpace.ClickedPieceAI(currentThread);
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

