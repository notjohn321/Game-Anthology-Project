using MahApps.Metro.Automation.Peers;
using Microsoft.Xaml.Behaviors.Layout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CSProj.Class_Library.Game.UserControls
{
    public partial class GridSpace : GamePiece
    {

        //attributes and constructor
        bool Highlighted { get; set; }
        public bool White { get; set; }

        public GameGrid currentGrid {  get; set; }
        private object[,] gridData { get; set; }
        private List<GridSpace> validMoves = new List<GridSpace>();
        public MainWindow main = (MainWindow)Application.Current.MainWindow;

        public GridSpace(string path, bool _White, bool _Highlighted)
        {
            InitializeComponent();
            setIcon(path);



            White = _White;
            Highlighted = _Highlighted;
        }


        //methods

        public override void ClickedPiece(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show("Clicked Grid Space!!!!!");

            //check if a piece is selected
            if(main.gameController.getSelectedCheckersPiece() != null)
            {
                //update the valid moves list and check if the pieces are the same
                validMoves = main.gameController.getValidMoves();
                foreach(GridSpace space in validMoves)
                {
                    //check if they are the same
                    if(object.Equals(space, this))
                    {
                        //move the piece
                        MessageBox.Show("YEESSS YESS YESSS");
                        RemovePieces();
                        MovePiece();

                        

                        //clear valid moves for that piece
                        main.gameController.getSelectedCheckersPiece().ClearValidMoves();

                        //check if a piece was removed
                        if (RemovePieces())
                        {
                            //carry out valid move check again
                            int posX = main.gameController.getSelectedCheckersPiece().getPosition()[0];
                            int posY = main.gameController.getSelectedCheckersPiece().getPosition()[1];

                            main.gameController.getSelectedCheckersPiece().FindValidMoves(1, new int[] { posX, posY });
                            main.gameController.setValidMoves(main.gameController.getSelectedCheckersPiece().GetValidMoves());
                            validMoves = main.gameController.getValidMoves();

                        }

                        //if there arent any other valid moves possiblem
                        if (validMoves.Count <= 0)
                        {
                            main.gameController.getSelectedCheckersPiece().Selected = false;
                            main.gameController.getSelectedCheckersPiece().ClearValidMoves();
                            main.gameController.setSelectedCheckersPiece(null);
                            main.gameController.setValidMoves(null);

                            

                            //swap turns
                            main.gameController.TurnTaken();
                        }

                        break;
                    }
                }

            }
        }

        public bool RemovePieces()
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

            GridSpace thisSpace = (GridSpace)gridData[thisPosY, thisPosX];

            if (thisSpace.White) // if the grid space is white
            {
                GridSpace piece = new GridSpace("Images/GridWhite.png", true, false);
                piece.setPosition(new int[] { newPosX, newPosY });

                gridData[newPosY, newPosX] = piece;

                piece.currentGrid = this.currentGrid;
                piece.currentGrid.setGridData(gridData);


            }
            else
            {
                GridSpace piece = new GridSpace("Images/GridBlack.png", false, false);
                piece.setPosition(new int[] { newPosX, newPosY });

                gridData[newPosY, newPosX] = piece;

                piece.currentGrid = this.currentGrid;
                piece.currentGrid.setGridData(gridData);


            }

            


                return true;


        }

        public void MovePiece()
        {
            //get position of this piece
            int thisPosY = getPosition()[1];
            int thisPosX = getPosition()[0];

            //get position of selectedpiece
            int swapPosY = main.gameController.getSelectedCheckersPiece().getPosition()[1];
            int swapPosX = main.gameController.getSelectedCheckersPiece().getPosition()[0];

            this.setPosition(new int[] { swapPosX, swapPosY });
            main.gameController.getSelectedCheckersPiece().setPosition(new int[] { thisPosX, thisPosY });

            //swap them in gridData
            gridData = currentGrid.returnGridData();

            gridData[thisPosY, thisPosX] = main.gameController.getSelectedCheckersPiece();
            gridData[swapPosY, swapPosX] = this;

            currentGrid.setGridData(gridData);

            //Refresh board
            currentGrid.RefreshBoard();

        }

    }
}
