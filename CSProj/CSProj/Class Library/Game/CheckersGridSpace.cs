using CSProj.Views;
using MahApps.Metro.Automation.Peers;
using Microsoft.Xaml.Behaviors.Layout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using static System.Net.Mime.MediaTypeNames;

namespace CSProj.Class_Library.Game.UserControls
{
    public partial class CheckersGridSpace : GamePiece
    {

        //checkers specific attributes
        public bool White { get; set; }



        //current grid being used by the game.
        public GameGrid currentGrid { get; set; }

        //gridData of board.
        private object[,] gridData { get; set; }

        //valid moves used in algorithms.
        public List<CheckersGridSpace> validMoves = new List<CheckersGridSpace>();

        //main used for gameController
        public MainWindow main { get; set; }





        public CheckersGridSpace(string path, bool _White, bool _Highlighted)
        {
            InitializeComponent();
            setIcon(path);


            White = _White;
            Highlighted = _Highlighted;

            System.Windows.Application.Current.Dispatcher.Invoke(() => { main = (MainWindow)System.Windows.Application.Current.MainWindow; });
        }


        //methods
        
        public override void ClickedPiece(object sender, MouseButtonEventArgs e)
        {


            gridData = main.gameController.currentGrid.returnGridData();
            //check if a piece is selected
            if (main.gameController.getSelectedCheckersPiece() != null)
            {
                //update the valid moves list and check if the pieces are the same
                validMoves = main.gameController.getValidMoves();
                foreach(CheckersGridSpace space in validMoves)
                {
                    //check if they are the same
                    if (this.getPosition()[0] == space.getPosition()[0] && this.getPosition()[1] == space.getPosition()[1])
                    {
                        //check for a win


                        //move the piece
                        RemovePieces(false);
                        MovePiece();

                        //find that moves new score.
                        main.gameController.EloSystem.MoveImpacts(currentGrid.returnGridData(), main.gameController.ReturnIfPlayer1Turn());



                        //clear valid moves for that piece
                        main.gameController.getSelectedCheckersPiece().ClearValidMoves();

                        //refresh to get rid of highlights
                        main.gameController.currentGrid.RefreshBoard();


                        //check if a piece was removed
                        if (RemovePieces(false))
                        {

                            //add a piece to the list view for the removed piece.
                            addPieceToListView();

                            //carry out valid move check again
                            int posX = main.gameController.getSelectedCheckersPiece().getPosition()[0];
                            int posY = main.gameController.getSelectedCheckersPiece().getPosition()[1];

                            main.gameController.getSelectedCheckersPiece().FindValidMoves(1, new int[] { posX, posY });
                            main.gameController.setValidMoves(main.gameController.getSelectedCheckersPiece().GetValidMoves());
                            validMoves = main.gameController.getValidMoves();
                            
                            //fix new grid data
                            main.gameController.currentGrid.setGridData(gridData);

                            //refresh to get update highlights
                            main.gameController.currentGrid.RefreshBoard();

                        }

                        //if there arent any other valid moves possiblem
                        if (validMoves.Count <= 0)
                        {

                            main.gameController.getSelectedCheckersPiece().Selected = false;
                            main.gameController.getSelectedCheckersPiece().ClearValidMoves();
                            main.gameController.setSelectedCheckersPiece(null);
                            main.gameController.setValidMoves(null);
                            main.gameController.DoubleMove = false;

                            //refresh to get rid of highlights
                            main.gameController.currentGrid.RefreshBoard();


                        }
                        else
                        {
                            main.gameController.DoubleMove = true;
                        }


                        switch (main.gameController.CheckersWinCheck())
                        {
                            case 0:
                                break;
                            case 1:
                                main.gameController.currentTimer.StopTimer();
                                WinPopUp winScreenP1 = new WinPopUp(1, main, null);

                                break;
                            case 2:
                                main.gameController.currentTimer.StopTimer();
                                WinPopUp winScreenP2 = new WinPopUp(2, main, null);

                                break;
                            case -1:
                                MessageBox.Show("An error has occured, both piece types are not on grid.");
                                break;
                        }

                        //swap turns
                        if (main.gameController.isGameInProgress() && !main.gameController.DoubleMove)
                        {
                            main.Dispatcher.BeginInvoke(() => { main.gameController.TurnTaken(); });
                        }


                        break;
                    }
                }

            }


            


        }

        public void ClickedPieceAI(Thread thread)
        {

            gridData = main.gameController.currentGrid.returnGridData();
            //check if a piece is selected
            if (main.gameController.getSelectedCheckersPiece() != null)
            {
                //update the valid moves list and check if the pieces are the same
                validMoves = main.gameController.getSelectedCheckersPiece().GetValidMoves();

                if(validMoves.Count != 0 )
                {
                    foreach (CheckersGridSpace space in validMoves)
                    {
                        //check if they are the same
                        if (this.getPosition()[0] == space.getPosition()[0] && this.getPosition()[1] == space.getPosition()[1])
                        {
                            //move the piece
                            RemovePieces(true);
                            MovePiece();


                            //clear valid moves for that piece
                            main.gameController.getSelectedCheckersPiece().ClearValidMoves();


                            //check if a piece was removed
                            if (RemovePieces(true))
                            {

                                //add a piece to the list view for the removed piece.
                                addPieceToListView();

                                //carry out valid move check again
                                int posX = main.gameController.getSelectedCheckersPiece().getPosition()[0];
                                int posY = main.gameController.getSelectedCheckersPiece().getPosition()[1];

                                main.gameController.getSelectedCheckersPiece().FindValidMoves(1, new int[] { posX, posY });
                                main.gameController.setValidMoves(main.gameController.getSelectedCheckersPiece().GetValidMoves());
                                validMoves = main.gameController.getValidMoves();

                                //fix new grid data
                                main.gameController.currentGrid.setGridData(gridData);


                            }

                            //if there arent any other valid moves possiblem
                            if (validMoves.Count <= 0)
                            {

                                main.gameController.getSelectedCheckersPiece().Selected = false;
                                main.gameController.getSelectedCheckersPiece().ClearValidMoves();
                                main.gameController.setSelectedCheckersPiece(null);
                                main.gameController.setValidMoves(null);
                                main.gameController.DoubleMove = false;

                                //refresh to get rid of highlights
                                ;

                                //swap turns
                                main.Dispatcher.BeginInvoke(() => { main.gameController.TurnTaken(); });


                            }
                            else
                            {
                                main.gameController.DoubleMove = true;

                                //cast and find the nearest space to move to
                                CheckersGridSpace movableSpace = main.gameController.getValidMoves()[0];

                                //move to it
                                movableSpace.ClickedPieceAI(thread);
                            }

                            main.Dispatcher.BeginInvoke(() => { main.gameController.currentGrid.setGridData(gridData); });
                            main.Dispatcher.BeginInvoke(() => { main.gameController.currentGrid.RefreshBoard(); });

                            int gameWon = main.gameController.CheckersWinCheck();

                            switch (gameWon)
                            {
                                case 0:
                                    break;
                                case 1:
                                    main.gameController.currentTimer.StopTimer();
                                    WinPopUp winScreenP1 = new WinPopUp(1, main, thread);

                                    break;
                                case 2:
                                    main.gameController.currentTimer.StopTimer();
                                    WinPopUp winScreenP2 = new WinPopUp(2, main, thread);


                                    break;
                                case -1:
                                    MessageBox.Show("An error has occured, both piece types are not on grid.");
                                    break;
                            }
                            

                            break;
                        }
                    }
                }
                

            }
        }

        public bool RemovePieces(bool AImove)
        {
            //take pos1, take pos2, find midpoint, remove piece at that point,
            //-try catch that, catch returns false, try returns true.

            //get position of this piece
            int thisPosY = getPosition()[1];
            int thisPosX = getPosition()[0];

            //get position of selectedpiece
            int swapPosY = main.gameController.getSelectedCheckersPiece().getPosition()[1];
            int swapPosX = main.gameController.getSelectedCheckersPiece().getPosition()[0];
            
            //midpoint positions
            int newPosX = 0;
            int newPosY = 0;
            
            //check if there is a remainder when finding the midpoint, if there is, then its not a hop over a piece.
            if((thisPosX+swapPosX) % 2 != 0 || (thisPosY+swapPosY) % 2 != 0)
            {
                return false;
            }
            newPosX = (thisPosX + swapPosX) / 2;
            newPosY = (thisPosY + swapPosY) / 2;

            CheckersGridSpace thisSpace = (CheckersGridSpace)gridData[thisPosY, thisPosX];

            if (thisSpace.White) // if the grid space is white
            {
                if (AImove)
                {
                    main.Dispatcher.BeginInvoke(() =>
                    {
                        CheckersGridSpace piece = new CheckersGridSpace("Images/Checkers/GridWhite.png", true, false);

                        piece.setPosition(new int[] { newPosX, newPosY });

                        gridData[newPosY, newPosX] = piece;

                        piece.currentGrid = this.currentGrid;
                        piece.currentGrid.setGridData(gridData);
                    });
                }
                else
                {
                    CheckersGridSpace piece = new CheckersGridSpace("Images/Checkers/GridWhite.png", true, false);

                    piece.setPosition(new int[] { newPosX, newPosY });

                    gridData[newPosY, newPosX] = piece;

                    piece.currentGrid = this.currentGrid;
                    piece.currentGrid.setGridData(gridData);
                }
                




            }
            else
            {
                CheckersGridSpace piece = new CheckersGridSpace("Images/Checkers/GridBlack.png", false, false);
                piece.setPosition(new int[] { newPosX, newPosY });

                gridData[newPosY, newPosX] = piece;

                piece.currentGrid = this.currentGrid;
                piece.currentGrid.setGridData(gridData);


            }




            return true;


        }

        public void MovePiece()
        {


            CheckersPiece selectedPiece = main.gameController.getSelectedCheckersPiece();

            //get position of this piece
            int thisPosY = getPosition()[1];
            int thisPosX = getPosition()[0];

            //get position of selectedpiece
            int swapPosY = selectedPiece.getPosition()[1];
            int swapPosX = selectedPiece.getPosition()[0];

            //set their positions to the new positions of the swap
            this.setPosition(new int[] { swapPosX, swapPosY });
            selectedPiece.setPosition(new int[] { thisPosX, thisPosY });

            //swap them in gridData
            gridData = currentGrid.returnGridData();

            

            //if they are at the end of the board, promote the piece
            //if player 1 & at the top of board
            if (selectedPiece.Player1 && thisPosY == 0)
            {
                //using gameController since thats a by-reference variable
                main.gameController.getSelectedCheckersPiece().Promoted = true;

            }
            //if player 2 & at the bottom of board
            else if (!selectedPiece.Player1 && thisPosY == 7)
            {
                //using gameController since thats a by-reference variable
                main.gameController.getSelectedCheckersPiece().Promoted = true;
                
            }

            //update GridData with the new pieces
            gridData[thisPosY, thisPosX] = selectedPiece;
            gridData[swapPosY, swapPosX] = this;

            //update GridData within the current Grid
            currentGrid.setGridData(gridData);



            //clear the booleans and the list of previous moves
            main.gameController.ClearPreviousMoves();

            //enable PreviousMove highlighting on the pieces that moved
            selectedPiece.PreviousMove = true;
            this.PreviousMove = true;

            //add these new moves as previous moves
            main.gameController.AddToPreviousMoves(this);
            main.gameController.AddToPreviousMoves(selectedPiece);

            //Refresh board
            currentGrid.RefreshBoard();

        }

        public void addPieceToListView()
        {


            //check whose turn it is to make sure the right piece is added
            if (main.gameController.ReturnIfPlayer1Turn())
            {
                //-----------add a black piece to player 1 list view

                //make an image object
                System.Windows.Controls.Image iconImage = new System.Windows.Controls.Image();

                //add that image to the listView
                main.gameController.player1ListView.Items.Add(iconImage);
                main.gameController.player1ListView.Items.Refresh();
            }
            else
            {
                if (!main.gameController.versusAI) //if not vs AI
                {
                    //---------add a white piece to player 2 list view

                    //make an image object
                    System.Windows.Controls.Image iconImage = new System.Windows.Controls.Image();

                    //add to listview
                    main.gameController.player2ListView.Items.Add(iconImage);

                    main.gameController.player2ListView.Items.Refresh();

                }
                else
                {

                    main.Dispatcher.Invoke(() =>
                    {
                        main.gameController.AddToPlayer2ListViewAI();
                    });
                
                    
                }

            }
            
        }

    }
}
