using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CSProj.Class_Library.Game.UserControls
{
    /// <summary>
    /// Interaction logic for GameController.xaml
    /// </summary>
    public partial class GameController : UserControl
    {
        //attributes
        private bool player1Turn { get; set; }
        public GameGrid currentGrid { get; set; }
        private List<object> PreviousMoveList { get; set; }

        //checkers exclusive
        private CheckersPiece selectedCheckersPiece { get; set; }
        private List<GridSpace> validMoves { get; set; }


        


        //constructors and methods
        public GameController()
        {
            InitializeComponent();
            player1Turn = true;
        }

        public bool ReturnIfPlayer1Turn()
        {
            return player1Turn;
        }

        public void TurnTaken()
        {
            player1Turn = !player1Turn;
        }

        //setters
        public void setSelectedCheckersPiece(CheckersPiece _selectedCheckersPiece)
        {
            selectedCheckersPiece = _selectedCheckersPiece;
        }

        public void setValidMoves(List<GridSpace> _validMoves)
        {
            validMoves = _validMoves;
        }
        
        public void AddToPreviousMoves(object Object)
        {
            PreviousMoveList.Add(Object);
        }

        public void ClearPreviousMoves()
        {
            //declare a var for gridData
            object[,] gridData = currentGrid.returnGridData();

            foreach (object Piece in PreviousMoveList)
            {
                //cast the piece
                GamePiece GamePieceCast = Piece as GamePiece;

                //find the position of it
                int posX = GamePieceCast.getPosition()[0];
                int posY = GamePieceCast.getPosition()[1];

                //change its previous move variable
                GamePieceCast.PreviousMove = false;

                //update GridData with the new updated piece
                gridData[posY, posX] = GamePieceCast;
            }
            //update gridData
            currentGrid.setGridData(gridData);

            //clear the list
            PreviousMoveList.Clear();
        }

        //getters
        public CheckersPiece getSelectedCheckersPiece()
        {
            return selectedCheckersPiece;
        }

        public List<GridSpace> getValidMoves() 
        {
            return validMoves; 
        }

    }
}
