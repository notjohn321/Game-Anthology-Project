using CSProj.Class_Library.Game.UserControls;
using CSProj.Views;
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


        //main
        private MainWindow main;
        ConnectFourCommands connectFourCmds;
        //attributes and constructors 


        public ConnectFourGridSpace(string path, bool _Player1, bool _Highlighted)
        {
            InitializeComponent();
            setIcon(path);
            Highlighted = _Highlighted;

            //mouse entering and leaving functions
            MouseEnter += OnMouseEnter;
            MouseLeave += OnMouseLeave;

            connectFourCmds = new ConnectFourCommands();
            System.Windows.Application.Current.Dispatcher.Invoke(() => { main = (MainWindow)System.Windows.Application.Current.MainWindow; });
        }

        //methods
        public void SetHighlighted(bool _Highlighted)
        {
            Highlighted = _Highlighted;
        }

        public void ClickedPieceAI(Thread thread)
        {
            bool full = connectFourCmds.AddPieceToColumn(getPosition()[0]);



            //clear past previous moves
            main.gameController.ClearPreviousMoves();

            //add new moves as previous moves
            connectFourCmds.SetPreviousMove(getPosition()[0], main.gameController.currentGrid.returnGridData());


            if (main.gameController.ConnectFourWinCheck(main.gameController.currentGrid.returnGridData(),false))  //if that move resulted in a win...
            {
                //display winning moves
                main.gameController.currentGrid.RefreshBoard();

                //end the game depending on which player won
                if (main.gameController.ReturnIfPlayer1Turn())
                {
                    main.gameController.currentTimer.StopTimer();
                    WinPopUp winScreenP1 = new WinPopUp(1, main, null);
                }
                else
                {
                    main.gameController.currentTimer.StopTimer();
                    WinPopUp winScreenP2 = new WinPopUp(2, main, null);
                }

            }
            else
            {

                //clear past previous moves
                main.gameController.ClearPreviousMoves();

                //add new moves as previous moves
                connectFourCmds.SetPreviousMove(getPosition()[0], main.gameController.currentGrid.returnGridData());

                main.Dispatcher.BeginInvoke(() => { main.gameController.currentGrid.RefreshBoard(); });

                main.Dispatcher.BeginInvoke(() => { main.gameController.TurnTaken(); });

            }
        }


        public override void ClickedPiece(object sender, MouseButtonEventArgs e)
        {
            //if it is the AI's turn, dont let a click occur.
            if(main.gameController.versusAI && !main.gameController.ReturnIfPlayer1Turn())
            {
                return;
            }

            bool full = connectFourCmds.AddPieceToColumn(getPosition()[0]);

            //assess move impacts
            main.gameController.EloSystem.MoveImpacts(main.gameController.currentGrid.returnGridData(), main.gameController.ReturnIfPlayer1Turn());


            if (!full)
            {

                //clear past previous moves
                main.gameController.ClearPreviousMoves();

                //add new moves as previous moves
                connectFourCmds.SetPreviousMove(getPosition()[0], main.gameController.currentGrid.returnGridData());


                if (main.gameController.ConnectFourWinCheck(main.gameController.currentGrid.returnGridData(), false))  //if that move resulted in a win...
                {
                    //display winning moves
                    main.gameController.currentGrid.RefreshBoard();

                    //end the game depending on which player won
                    if (main.gameController.ReturnIfPlayer1Turn())
                    {
                        main.gameController.currentTimer.StopTimer();
                        WinPopUp winScreenP1 = new WinPopUp(1, main, null);
                    }
                    else
                    {
                        main.gameController.currentTimer.StopTimer();
                        WinPopUp winScreenP2 = new WinPopUp(2, main, null);
                    }

                }
                else
                {

                    //clear past previous moves
                    main.gameController.ClearPreviousMoves();

                    //add new moves as previous moves
                    connectFourCmds.SetPreviousMove(getPosition()[0], main.gameController.currentGrid.returnGridData());

                    main.gameController.currentGrid.RefreshBoard();

                    main.gameController.TurnTaken();
                }

            }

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
