using CSProj.Class_Library.Game.UserControls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace CSProj.Class_Library.Game
{
    public partial class ConnectFourGridSpace : GamePiece
    {
        //attributes and constructors 

        //main
        private MainWindow main = (MainWindow)Application.Current.MainWindow;

        public ConnectFourGridSpace(string path, bool _Player1, bool _Highlighted)
        {
            InitializeComponent();
            setIcon(path);
            Highlighted = _Highlighted;

            //mouse entering and leaving functions
            MouseEnter += OnMouseEnter;
            MouseLeave += OnMouseLeave;
        }

        //methods
        public void SetHighlighted(bool _Highlighted)
        {
            Highlighted = _Highlighted;
        }

        public override void ClickedPiece(object sender, MouseButtonEventArgs e)
        {
            //variables
            int lastAvaliableSpace = -1;

            //get gridData
            object[,] gridData = main.gameController.currentGrid.returnGridData();

            //get posX
            int posX = getPosition()[0];

            //go through the column from top to bottom until you find the last free space
            for(int i = 0; i< 6; i++)
            {
                if (gridData[i,posX].GetType() == typeof(ConnectFourGridSpace))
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

            //if the column is full, return
            if (lastAvaliableSpace == -1)
            {
                return;
            }

            //if it is not full, place a piece of the right player type in that spot in gridData and refresh board
            if (main.gameController.ReturnIfPlayer1Turn()) //player 1
            {
                //define a new piece and set its position
                ConnectFourPiece piece = new ConnectFourPiece("Images/Connect Four/ConnectFourPlayer1.png", true, true);
                piece.setPosition(new int[2] {posX, lastAvaliableSpace});

                //set that piece in gridData
                gridData[lastAvaliableSpace, posX] = piece; 
            }
            else
            {
                //define a new piece and set its position
                ConnectFourPiece piece = new ConnectFourPiece("Images/Connect Four/ConnectFourPlayer2.png", false, true);
                piece.setPosition(new int[2] { posX, lastAvaliableSpace });

                //set that piece in gridData
                gridData[lastAvaliableSpace, posX] = piece;
            }

            main.gameController.currentGrid.RefreshBoard();

            //carry out a winCheck to see if any player has won
            //if a player has won, four sequential pieces must be selected and highlighted correctly
            //refresh the board
            //end game and show winPopUp
            //otherwise, swap turn
            main.gameController.TurnTaken();
        }

        public void OnMouseEnter(object sender, MouseEventArgs e)
        {
            //define GridData
            object[,] gridData = main.gameController.currentGrid.returnGridData();

            //get the X value of the position
            int xPos = getPosition()[0];

            //go through each object in the column that the gridSpace is in.
            for (int i = 0; i < 6; i++)
            {

                //set the Icon depending on what piece is in the position
                if (gridData[i,xPos].GetType() == typeof(ConnectFourGridSpace))
                {
                    //update the space
                    ConnectFourGridSpace gridSpace = (ConnectFourGridSpace)gridData[i, xPos];
                    gridSpace.Highlighted = true;

                    //add back into GridData
                    gridData[i,xPos] = gridSpace;
                }
                else if (gridData[i,xPos].GetType() == typeof(ConnectFourPiece))
                {
                    //update the piece
                    ConnectFourPiece piece = (ConnectFourPiece)gridData[i,xPos];
                    piece.Highlighted = true;

                    //add back into GridData
                    gridData[i,xPos] = piece;
                }

            }

            //set gridData
            main.gameController.currentGrid.setGridData(gridData);

            //refresh board
            main.gameController.currentGrid.RefreshBoard();
        }

        public void OnMouseLeave(object sender, MouseEventArgs e)
        {
            //define GridData
            object[,] gridData = main.gameController.currentGrid.returnGridData();

            //get the X value of the position
            int xPos = getPosition()[0];

            //go through each object in the column that the gridSpace is in.
            for (int i = 0; i < 6; i++)
            {

                //set the Icon depending on what piece is in the position
                if (gridData[i, xPos].GetType() == typeof(ConnectFourGridSpace))
                {
                    //update the space
                    ConnectFourGridSpace gridSpace = (ConnectFourGridSpace)gridData[i, xPos];
                    gridSpace.Highlighted = false;

                    //add back into GridData
                    gridData[i, xPos] = gridSpace;
                }
                else if (gridData[i, xPos].GetType() == typeof(ConnectFourPiece))
                {
                    //update the piece
                    ConnectFourPiece piece = (ConnectFourPiece)gridData[i, xPos];
                    piece.Highlighted = false;

                    //add back into GridData
                    gridData[i, xPos] = piece;
                }

            }

            //set gridData
            main.gameController.currentGrid.setGridData(gridData);

            //refresh board
            main.gameController.currentGrid.RefreshBoard();
        }



    }
}
