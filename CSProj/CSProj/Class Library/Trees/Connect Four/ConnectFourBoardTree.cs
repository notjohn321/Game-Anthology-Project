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
        private object[,] gridData {  get; set; }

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

        }

        public void CreateNodes(object[,] gridData, bool Player1, int BackwardsPointer, int Depth)
        {
            foreach (object piece in gridData)
            {
                //make srue the piece is a connect four piece
                if(piece.GetType() == typeof(ConnectFourPiece))
                {
                    //cast to connect four piece
                    ConnectFourPiece c4_piece = (ConnectFourPiece)piece;

                    //make sure it's the player's piece
                    if(c4_piece.Player1 == Player1)
                    {
                        //get the start position
                        int[] startPos = c4_piece.getPosition();

                        //find all the avaliable spaces to move in
                        List<ConnectFourGridSpace> validMoves = new List<ConnectFourGridSpace>();
                        validMoves = connectFourCommands.FindValidMoves(gridData);

                        //go through each valid move
                        foreach(ConnectFourGridSpace Move in validMoves)
                        {
                            // ----------------- INITIAL SCORE FINDER -------------

                            //undo the move that just occured
                            c4_piece.setPosition(startPos);

                            //make a node from the existing data
                            ConnectFourNode newNode = new ConnectFourNode();
                            newNode.BackwardPointer = BackwardsPointer;
                            newNode.movedSpace = Move;
                            newNode.DepthOfNode = Depth;

                            //carry out the move virtually and get the gridData from that.

                            //findNodeTotalScore

                            //wincheck

                            //add to the list

                        }
                    }
                }
            }

            //add forwards pointers for each move
        }

        public object[,] VirtualMove(object[,] gridData, ConnectFourGridSpace columnToAddTo, bool Player1)
        {
            //Go through grid data and copy over all the pieces
            //when the second index of gridData matches the first index of the column to add to, check if it is a checkers piece
            //if it is, go up by one and replace it with a new piece
            //alter a flag that then prevents any other pieces being altered in that column if a piece has already been added.
        }


    }
}
