using CSProj.Class_Library.Accounts;
using CSProj.Class_Library.AI;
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
        public bool versusAI { get; set; } = false;
        public int WhichGame { get; set; }

        private bool GameInProgress = false;
        public bool AccountsSwapped = false;

        public GameGrid currentGrid { get; set; }

        private List<object> PreviousMoveList = new List<object>();

        public GameTimer currentTimer { get; set; }
        public Label player1TurnText { get; set; }
        public Label player2TurnText {  get; set; }
        public PlayerAccount player1Account { get; set; }
        public PlayerAccount player2Account { get; set; }
        

        //checkers exclusive
        private CheckersPiece selectedCheckersPiece { get; set; }
        private List<CheckersGridSpace> validMoves { get; set; }
        public ListView player1ListView { get; set; }
        public ListView player2ListView { get; set; }
        public bool DoubleMove { get; set; }

        //ELO
        public ELOSystem EloSystem = new ELOSystem();

        //AI
        public CheckersOpponent CheckersOpp = new CheckersOpponent();


        //constructors and methods
        public GameController()
        {
            InitializeComponent();
            player1Turn = true;
        }

        public void AddToPlayer2ListViewAI()
        {
            System.Windows.Controls.Image iconImage = new System.Windows.Controls.Image();

            player2ListView.Items.Add(iconImage);
            player2ListView.Items.Refresh();
        }
        public bool ReturnIfPlayer1Turn()
        {
            return player1Turn;
        }

        public void TurnTaken()
        {
            //swap the player turn text.
            if (player1Turn)
            {
                player1Turn = false;
                player1TurnText.Visibility = Visibility.Hidden;
                player2TurnText.Visibility= Visibility.Visible;
                
                //if you're playing against an AI, carry out an AI move.
                if (versusAI)
                {
                    CheckersOpp.MovePiece();
                }
            }
            else
            {
                player1Turn = true;
                player1TurnText.Visibility = Visibility.Visible;
                player2TurnText.Visibility = Visibility.Hidden;

            }
            
            
        }

        public void EndGame()
        {
            //clear all values
            GameInProgress = false;
            player1Turn = true;
            currentGrid = null;
            currentTimer = null;

            //clear all values related to checkers
            selectedCheckersPiece = null;
            PreviousMoveList.Clear();
        }
        
        //WIN CHECKS
        public int CheckersWinCheck() // 0 = Nothing, 1 = P1 win, 2 = P2 win
        {
            object[,] gridData = currentGrid.returnGridData();
            bool player1PiecesThere = false;
            bool player2PiecesThere = false;

            foreach (var Piece in gridData)
            {
                //try to cast to CheckersPiece
                if(Piece.GetType() == typeof(CheckersPiece))
                {
                    CheckersPiece currentPiece = (CheckersPiece)Piece;

                    //if it's player 1, then set P1PiecesThere to true
                    if (currentPiece.Player1)
                    {
                        player1PiecesThere = true;
                    }
                    else
                    {
                        player2PiecesThere = true;
                    }
                }
               

                //if both pieces are present
                if (player1PiecesThere && player2PiecesThere)
                {
                    return 0;
                }

            }
            
            if (player1PiecesThere && !player2PiecesThere)  //if just p1 pieces there
            {
                return 1;
            }
            else if (player2PiecesThere && !player1PiecesThere)  //if just p2 pieces there
            {
                return 2;
            }

            //-1 = error occured here
            return -1;
        }

        public int ConnectFourWinCheck() // 0 = Nothing 
        {
            return 0;
        }

        //setters
        public void setSelectedCheckersPiece(CheckersPiece _selectedCheckersPiece)
        {
            selectedCheckersPiece = _selectedCheckersPiece;
        }

        public bool isGameInProgress()
        {
            return GameInProgress;
        }

        public void setGameInProgress(bool value)
        {
            GameInProgress = value;
        }

        public void setValidMoves(List<CheckersGridSpace> _validMoves)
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

            //check if the list is empty - i.e. move 0 occuring, to prevent crashes
            if(PreviousMoveList.Count == 0)
            {
                return;
            }

            if(WhichGame == 0)  //checkers
            {
                //in previousMoveList, index 0 is the GridSpace. index 1 is the CheckersPiece
                CheckersGridSpace movedGridSpace = (CheckersGridSpace)PreviousMoveList[0];
                CheckersPiece movedCheckersPiece = (CheckersPiece)PreviousMoveList[1];

                //get x and y positions
                int grid_posX = movedGridSpace.getPosition()[0];
                int grid_posY = movedGridSpace.getPosition()[1];

                int piece_posX = movedCheckersPiece.getPosition()[0];
                int piece_posY = movedCheckersPiece.getPosition()[1];

                //change its previous move variable
                movedCheckersPiece.PreviousMove = false;
                movedGridSpace.PreviousMove = false;

                //update GridData with the new updated piece
                gridData[grid_posY, grid_posX] = movedGridSpace;
                gridData[piece_posY, piece_posX] = movedCheckersPiece;
            }
            else if(WhichGame == 1)
            {
                //define xPos here
                int xPos;

                //find the xPos via PreviousMoveList
                if (PreviousMoveList[0].GetType() == typeof(ConnectFourGridSpace))
                {
                    ConnectFourGridSpace pieceFromList = (ConnectFourGridSpace)PreviousMoveList[0];
                    xPos = pieceFromList.getPosition()[0];
                }
                else
                {
                    ConnectFourPiece pieceFromList = (ConnectFourPiece)PreviousMoveList[0];
                    xPos = pieceFromList.getPosition()[0];
                }

                //go through each piece in the column
                for (int i = 0; i < PreviousMoveList.Count; i++)
                {
                    if (gridData[i, xPos].GetType() == typeof(ConnectFourGridSpace))
                    {
                        //find type of piece in that column
                        ConnectFourGridSpace piece = (ConnectFourGridSpace)gridData[i, xPos];

                        //clear that pieces value
                        piece.PreviousMove = false;

                        //add to gridData
                        gridData[i,xPos] = piece;

                    }
                    else
                    {
                        //find type of piece in that column
                        ConnectFourPiece piece = (ConnectFourPiece)gridData[i, xPos];

                        //clear that pieces value
                        piece.PreviousMove = false;

                        //add to gridData
                        gridData[i, xPos] = piece;
                    }

                }

                //clear the list
                PreviousMoveList.Clear();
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

        public List<CheckersGridSpace> getValidMoves() 
        {
            return validMoves; 
        }

    }
}
