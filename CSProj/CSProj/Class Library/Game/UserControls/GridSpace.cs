using MahApps.Metro.Automation.Peers;
using Microsoft.Xaml.Behaviors.Layout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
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

        public List<CheckersPiece> piecesToTakeAway = new List<CheckersPiece>();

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
                        MessageBox.Show("YEESSS YESS YESSS");
                        RemovePieces();
                        MovePiece();
                        break;
                    }
                }

            }
        }

        public void RemovePieces()
        {
            foreach(CheckersPiece piece in piecesToTakeAway)
            {
                int posX = piece.getPosition()[0];
                int posY = piece.getPosition()[1];

                GamePiece space = new GamePiece();

                gridData[posY, posX] = space;

                currentGrid.RefreshBoard();
            }
        }

        public void MovePiece()
        {
            //get position of this piece
            int thisPosY = getPosition()[1];
            int thisPosX = getPosition()[0];

            //get position of selectedpiece
            int swapPosY = main.gameController.getSelectedCheckersPiece().getPosition()[1];
            int swapPosX = main.gameController.getSelectedCheckersPiece().getPosition()[0];

            //swap them in gridData
            gridData = currentGrid.returnGridData();

            gridData[thisPosY, thisPosX] = main.gameController.getSelectedCheckersPiece();
            gridData[swapPosY, swapPosX] = this;

            currentGrid.setGridData(gridData);

            //Refresh board
            currentGrid.RefreshBoard();

            //clear selection
            main.gameController.getSelectedCheckersPiece().Selected = false;
            main.gameController.getSelectedCheckersPiece().ClearValidMoves();
            main.gameController.setSelectedCheckersPiece(null);
            main.gameController.setValidMoves(null);

            //swap turns.
            main.gameController.TurnTaken();
        }

    }
}
