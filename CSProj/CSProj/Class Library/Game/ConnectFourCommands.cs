using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace CSProj.Class_Library.Game
{
    //THIS CLASS HOLDS COMMANDS THAT ARE USED BETWEEN THE CONNECT FOUR GRIDSPACES AND PIECES
    public partial class ConnectFourCommands
    {
        private MainWindow main;

        public ConnectFourCommands()
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() => { main = (MainWindow)System.Windows.Application.Current.MainWindow; });
        }

        public bool AddPieceToColumn(int posX)
        {
            //variables
            int lastAvaliableSpace = -1;

            //get gridData
            object[,] gridData = main.gameController.currentGrid.returnGridData();

            //go through the column from top to bottom until you find the last free space
            for (int i = 0; i < 6; i++)
            {
                if (gridData[i, posX].GetType() == typeof(ConnectFourGridSpace))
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

            //if the column is full, return true
            if (lastAvaliableSpace == -1)
            {
                return true;
            }

            


            //if it is not full, place a piece of the right player type in that spot in gridData and refresh board
            if (main.gameController.ReturnIfPlayer1Turn()) //player 1
            {

                //define a new piece and set its position
                ConnectFourPiece piece = new ConnectFourPiece("Images/Connect Four/ConnectFourPlayer1.png", true, true);
                piece.setPosition(new int[2] { posX, lastAvaliableSpace });

                //set that piece in gridData
                gridData[lastAvaliableSpace, posX] = piece;
            }
            else
            {
                //define a new piece and set its position
                if (main.gameController.versusAI)
                {
                    //if VS AI, dont highlight it
                    main.Dispatcher.BeginInvoke(() =>
                    {
                        ConnectFourPiece piece = new ConnectFourPiece("Images/Connect Four/ConnectFourPlayer2.png", false, false);
                        piece.setPosition(new int[2] { posX, lastAvaliableSpace });

                        //set that piece in gridData
                        gridData[lastAvaliableSpace, posX] = piece;
                    });

                }
                else
                {
                    ConnectFourPiece piece = new ConnectFourPiece("Images/Connect Four/ConnectFourPlayer2.png", false, true);
                    piece.setPosition(new int[2] { posX, lastAvaliableSpace });

                    //set that piece in gridData
                    gridData[lastAvaliableSpace, posX] = piece;
                }


            }

            //set grid data
            main.gameController.currentGrid.setGridData(gridData);

            //refresh board
            main.gameController.currentGrid.RefreshBoard();

            return false;
        }

        public void SetPreviousMove(int posX, object[,] gridData)
        {
            //go through each piece in the column
            for(int i = 0; i < 6; i++)
            {
                if (gridData[i, posX].GetType() == typeof(ConnectFourGridSpace))
                {
                    //set as previous move
                    ConnectFourGridSpace piece = (ConnectFourGridSpace)gridData[i,posX];
                    piece.PreviousMove = true;

                    //set back to grid data
                    gridData[i, posX] = piece;

                }
                else
                {
                    //set as previous move
                    ConnectFourPiece piece = (ConnectFourPiece)gridData[i, posX];
                    piece.PreviousMove = true;
                    main.gameController.AddToPreviousMoves(piece);

                    //set back to grid data
                    gridData[i, posX] = piece;

                    //this is done to end the for loop.
                    i = 6;
                }
            }

            main.gameController.currentGrid.setGridData(gridData);

        }

        public List<ConnectFourGridSpace> FindValidMoves(object[,] gridData)
        {
            //this list will return all the valid GridSpaces
            List<ConnectFourGridSpace> ReturnList = new List<ConnectFourGridSpace>();

            //go through each column
            for(int i = 0; i < 7; i++)
            {
                //go through each space in that column
                for(int j = 0; j < 6; j++)
                {
                    //if the gridData at that position is an empty space
                    if (gridData[j,i].GetType() == typeof(ConnectFourGridSpace))
                    {
                        //add that position to ReturnList
                        ConnectFourGridSpace validMove = (ConnectFourGridSpace)gridData[j,i];

                        ReturnList.Add(validMove);

                        //stop looking through this column.
                        j = 6;
                    }

                }
            }

            return ReturnList;

        }

        //returns a list of positions of all the pieces around it
        public List<int[]> FindPiecesAroundPosition(int[] pos, bool player1, int Score)
        {
            //define list of positions
            List<int[]> positionList = new List<int[]>();

            //define x and y
            int x = pos[0];
            int y = pos[1];

            //get gridData
            object[,] gridData = main.gameController.currentGrid.returnGridData();

            //check horizontal
            //input check
            if (x-1 >= 0)
            {
                //LEFT
                if (gridData[y,x-1].GetType() == typeof(ConnectFourPiece))
                {
                    //define piece
                    ConnectFourPiece piece = (ConnectFourPiece)gridData[y,x-1];

                    //check if it's the correct player type
                    if(piece.Player1 == player1)
                    {
                        //add to position list
                        positionList.Add(piece.getPosition());
                    }

                }
            }
            //input check
            if(x+1 <= 6)
            {
                //RIGHT
                if (gridData[y, x + 1].GetType() == typeof(ConnectFourPiece))
                {
                    //define piece
                    ConnectFourPiece piece = (ConnectFourPiece)gridData[y, x + 1];

                    //check if it's the correct player type
                    if (piece.Player1 == player1)
                    {
                        //add to position list
                        positionList.Add(piece.getPosition());
                    }

                }
            }

            //check vertical
            if(y-1 >= 0)
            {
                //UP
                if (gridData[y-1, x].GetType() == typeof(ConnectFourPiece))
                {
                    //define piece
                    ConnectFourPiece piece = (ConnectFourPiece)gridData[y-1, x];

                    //check if it's the correct player type
                    if (piece.Player1 == player1)
                    {
                        //add to position list
                        positionList.Add(piece.getPosition());
                    }

                }

            }
            if (y + 1 <= 5)
            {
                //DOWN
                if (gridData[y + 1, x].GetType() == typeof(ConnectFourPiece))
                {
                    //define piece
                    ConnectFourPiece piece = (ConnectFourPiece)gridData[y + 1, x];

                    //check if it's the correct player type
                    if (piece.Player1 == player1)
                    {
                        //add to position list
                        positionList.Add(piece.getPosition());
                    }

                }

            }

            //check diagonals '\'
            if (y - 1 >= 0 && x-1 >= 0)
            {
                //UP LEFT
                if (gridData[y - 1, x-1].GetType() == typeof(ConnectFourPiece))
                {
                    //define piece
                    ConnectFourPiece piece = (ConnectFourPiece)gridData[y - 1, x-1];

                    //check if it's the correct player type
                    if (piece.Player1 == player1)
                    {
                        //add to position list
                        positionList.Add(piece.getPosition());
                    }

                }

            }
            if (y + 1 <= 5 && x+1 <= 6)
            {
                //DOWN RIGHT
                if (gridData[y + 1, x + 1].GetType() == typeof(ConnectFourPiece))
                {
                    //define piece
                    ConnectFourPiece piece = (ConnectFourPiece)gridData[y + 1, x + 1];

                    //check if it's the correct player type
                    if (piece.Player1 == player1)
                    {
                        //add to position list
                        positionList.Add(piece.getPosition());
                    }

                }

            }


            //check diagonals '/'
            if (y - 1 >= 0 && x + 1 <= 6)
            {
                //UP RIGHT
                if (gridData[y - 1, x + 1].GetType() == typeof(ConnectFourPiece))
                {
                    //define piece
                    ConnectFourPiece piece = (ConnectFourPiece)gridData[y - 1, x + 1];

                    //check if it's the correct player type
                    if (piece.Player1 == player1)
                    {
                        //add to position list
                        positionList.Add(piece.getPosition());
                    }

                }

            }
            if (y + 1 <= 5 && x - 1 >= 0)
            {
                //DOWN LEFT
                if (gridData[y + 1, x - 1].GetType() == typeof(ConnectFourPiece))
                {
                    //define piece
                    ConnectFourPiece piece = (ConnectFourPiece)gridData[y + 1, x - 1];

                    //check if it's the correct player type
                    if (piece.Player1 == player1)
                    {
                        //add to position list
                        positionList.Add(piece.getPosition());
                    }

                }

            }


            return positionList;


        }

    }
}
