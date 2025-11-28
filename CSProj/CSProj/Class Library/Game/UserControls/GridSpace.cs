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
        private MainWindow main = (MainWindow)Application.Current.MainWindow;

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
                        //Move Piece
                        break;
                    }
                }

            }
        }

        public void RemovePieces()
        {

        }

        public void MovePiece()
        {

        }

    }
}
