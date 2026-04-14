using CSProj.Class_Library.Accounts;
using CSProj.Class_Library.AI;
using System;
using System.Collections.Generic;
using System.IO.Packaging;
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
        
        //0 = Checkers
        //1 = Connect Four
        //2 = Battleships Phase One
        //3 = Battleships Phase Two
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



        //connect four exclusive
        public List<ConnectFourPiece> winningConnectFourPieces = new List<ConnectFourPiece>();



        //battleships exclusive
        public BattleshipsPiece selectedBattleshipsPiece { get; set; }
        public int BattleshipPiecesPlacedOnBoard = 0;

        //-stores where all the pieces were placed in phase 1
        public object[,] BattleshipsPlayer1PiecePositions { get; set; }
        public object[,] BattleshipsPlayer2PiecePositions { get; set; }

        //-temporarily stores each placed gridspace to allow for the pieces to then be added as linked ship pieces
        public List<BattleshipsGridSpace> BattleshipsTempGridSpaceList = new List<BattleshipsGridSpace>();

        //-stores rotation
        public bool BattleshipsRotateClicked = false;

        //-stores the pieces that can be placed during phase one 
        public List<BattleshipsPiece> BattleshipsPiecesToPlace { get; set; }

        //-stores the gameplay moves of each player, [all the gridData pieces]
        public object[,] BattleshipsPlayer1GridData { get; set; }
        public object[,] BattleshipsPlayer2GridData { get; set; }

        //-gameplay variables
        public bool BattleshipsFirstShot = true;
        public int BattleshipsShotsLeft = 1;
        public int BattleshipsSunkPlayer1 = 0;
        public int BattleshipsSunkPlayer2 = 0;
        private bool BattleshipsJustTurnedPage = true;

        public ListView BattleshipsMissileListView { get; set; }

        //ELO
        public ELOSystem EloSystem = new ELOSystem();

        //AI
        public CheckersOpponent CheckersOpp = new CheckersOpponent();
        public ConnectFourOpponent ConnectFourOpp = new ConnectFourOpponent();
        public BattleshipsOpponent BattleshipsOpp = new BattleshipsOpponent();

        //constructors and methods
        public GameController()
        {
            InitializeComponent();
            player1Turn = true;


            //TO AVOID ERRORS, DEFINING THE GRIDS HERE.
            object[,] BattleshipsData = new object[10, 10];

            for(int i = 0; i < 10; i++)
            {
                for (int j = 0; j < 10; j++)
                {
                    BattleshipsGridSpace piece = new BattleshipsGridSpace(2,0,false);
                    BattleshipsData[i,j] = piece;

                }
            }

            BattleshipsPlayer1GridData = BattleshipsData;
            BattleshipsPlayer2GridData = BattleshipsData;
        }

        public void AddToPlayer2ListViewAI()
        {
            System.Windows.Controls.Image iconImage = new System.Windows.Controls.Image();

            player2ListView.Items.Add(iconImage);
            player2ListView.Items.Refresh();
        }
        
        public void AddToBattleshipsListView(int TimesToAdd) 
        {
            //define an Item
            System.Windows.Controls.Image iconImage = new System.Windows.Controls.Image();

            //add as many as the input gives
            for (int i = 0; i< TimesToAdd; i++) 
            {
                BattleshipsMissileListView.Items.Add(iconImage);

                //redefine IconImage
                iconImage = new System.Windows.Controls.Image();
            }

            //refresh
            BattleshipsMissileListView.Items.Refresh();
        }

        public void RemoveFromBattleshipsListView()
        {
            //get the amount of missiles
            int NumOfMissiles = BattleshipsMissileListView.Items.Count;

            //remove at the last index
            BattleshipsMissileListView.Items.RemoveAt(NumOfMissiles-1);

            //refresh
            BattleshipsMissileListView.Items.Refresh();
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
                    switch (WhichGame)
                    {
                        case 0:
                            CheckersOpp.MovePiece();
                            break;
                        case 1:
                            ConnectFourOpp.CarryOutMove();
                            break;
                        case 2: //placing ships
                            BattleshipsOpp.PlaceShip(currentGrid.returnGridData());
                            break;
                        case 3: //missile phase
                            
                            //update missiles
                            BattleshipsShotsLeft = 1;
                            BattleshipsFirstShot = true;

                            AddToBattleshipsListView(1);

                            BattleshipsOpp.CarryOutHit();
                            break;



                    }
                }
            }
            else
            {
                player1Turn = true;
                player1TurnText.Visibility = Visibility.Visible;
                player2TurnText.Visibility = Visibility.Hidden;

            }
            
            if(WhichGame == 3)
            {
                BattleshipsShotsLeft = 1;
                BattleshipsFirstShot = true;

                //add to battleships List View
                if (BattleshipsJustTurnedPage)
                {
                    BattleshipsJustTurnedPage = false;
                }
                else
                {

                    AddToBattleshipsListView(1);
                    
                    
                }

            }


        }

        public void EndGame()
        {
            //clear all values
            GameInProgress = false;
            player1Turn = true;
            currentGrid = null;
            currentTimer = null;
            WhichGame = -1;

            //clear all values related to checkers
            selectedCheckersPiece = null;
            PreviousMoveList.Clear();

            versusAI = false;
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

        public bool ConnectFourWinCheck(object[,] gridData, bool Virtual) // false = no win, true = win.
        {
            //null fix
            if(PreviousMoveList.Count == 0)
            {
                ClearPreviousMoves();
                return false;
            }
            //variables defined by the last move taken
            ConnectFourPiece piece = (ConnectFourPiece)PreviousMoveList[0];
            int[] startPosition = piece.getPosition();         //position of last placed piece
            int[] currentPosition = startPosition;             //used to traverse the grid
            int piecesInARow = 1;                              //used to count and find wins

            bool player1 = piece.Player1;
            bool keepChecking = true;                          //used for the do While loops to determine whether to move on or not

            winningConnectFourPieces.Add(piece);

            #region HORIZONTAL AXIS CHECKS

            do //checking horizontal axis going Left first
            {
                //boundary check
                if (currentPosition[0]-1 < 0)
                {
                    keepChecking = false;
                    
                }
                else
                {
                    if (gridData[currentPosition[1], currentPosition[0] - 1].GetType() != typeof(ConnectFourPiece)) 
                    {
                        //if its not a connect four piece, stop checking
                        keepChecking = false;
                    }
                    else //this runs if the piece to the left is a connect four piece
                    {

                        //define piece to the left
                        ConnectFourPiece pieceToLeft = (ConnectFourPiece)gridData[currentPosition[1], currentPosition[0] - 1];
                        
                        //player check
                        if (pieceToLeft.Player1 != player1)
                        {
                            //if they're not the same player's piece, stop checking
                            keepChecking = false;
                        }
                        else //this runs if the piece to the left is a connect four piece which is of the same player type
                        {
                            piecesInARow++;

                            //add piece to winning moves
                            winningConnectFourPieces.Add(pieceToLeft);

                            //set new starting position at the piece to the left.
                            currentPosition = pieceToLeft.getPosition();
                        }

                    }
                }

            } while (keepChecking && piecesInARow != 4);
            

            //check for a win
            if(piecesInARow == 4)
            {
                ConnectFourUpdateWinningMoves(Virtual);
                return true;
            }

            //update startpos back to the last placed piece
            currentPosition = startPosition;

            //reset keepChecking
            keepChecking = true;


            do //checking horizontal axis going Right
            {
                //boundary check
                if (currentPosition[0] + 1 > 6)
                {
                    keepChecking = false;

                }
                else
                {
                    if (gridData[currentPosition[1], currentPosition[0] + 1].GetType() != typeof(ConnectFourPiece))
                    {
                        //if its not a connect four piece, stop checking
                        keepChecking = false;
                    }
                    else //this runs if the piece to the right is a connect four piece
                    {

                        //define piece to the right
                        ConnectFourPiece pieceToRight = (ConnectFourPiece)gridData[currentPosition[1], currentPosition[0] + 1];

                        //player check
                        if (pieceToRight.Player1 != player1)
                        {
                            //if they're not the same player's piece, stop checking
                            keepChecking = false;
                        }
                        else //this runs if the piece to the right is a connect four piece which is of the same player type
                        {
                            piecesInARow++;

                            //add piece to winning moves
                            winningConnectFourPieces.Add(pieceToRight);

                            //set new starting position at the piece to the right.
                            currentPosition = pieceToRight.getPosition();
                        }

                    }
                }

            } while (keepChecking && piecesInARow != 4);

            //check for a win
            if (piecesInARow == 4)
            {
                ConnectFourUpdateWinningMoves(Virtual);
                return true;
            }

            //update startpos back to the last placed piece
            currentPosition = startPosition;

            //reset keepChecking
            keepChecking = true;

            #endregion

            //HORIZONTAL AXIS CHECKED, NO WIN MEANS CLEAR VARIABLES.
            piecesInARow = 1;
            winningConnectFourPieces.Clear();
            winningConnectFourPieces.Add(piece); //this is the starting piece

            #region VERTICAL AXIS CHECKS

            do //checking vertical axis going Up first
            {
                //boundary check
                if (currentPosition[1] + 1 > 5)
                {
                    keepChecking = false;

                }
                else
                {
                    if (gridData[currentPosition[1] + 1, currentPosition[0]].GetType() != typeof(ConnectFourPiece))
                    {
                        //if its not a connect four piece, stop checking
                        keepChecking = false;
                    }
                    else //this runs if the piece above is a connect four piece
                    {

                        //define piece above
                        ConnectFourPiece pieceAbove = (ConnectFourPiece)gridData[currentPosition[1]+1, currentPosition[0]];

                        //player check
                        if (pieceAbove.Player1 != player1)
                        {
                            //if they're not the same player's piece, stop checking
                            keepChecking = false;
                        }
                        else //this runs if the piece above is a connect four piece which is of the same player type
                        {
                            piecesInARow++;

                            //add piece to winning moves
                            winningConnectFourPieces.Add(pieceAbove);

                            //set new starting position at the piece above.
                            currentPosition = pieceAbove.getPosition();
                        }

                    }
                }

            } while (keepChecking && piecesInARow != 4);


            //check for a win
            if (piecesInARow == 4)
            {
                ConnectFourUpdateWinningMoves(Virtual);
                return true;
            }

            //update startpos back to the last placed piece
            currentPosition = startPosition;

            //reset keepChecking
            keepChecking = true;


            do //checking vertical axis going Down
            {
                //boundary check
                if (currentPosition[1] - 1 < 0)
                {
                    keepChecking = false;

                }
                else
                {
                    if (gridData[currentPosition[1]-1, currentPosition[0]].GetType() != typeof(ConnectFourPiece))
                    {
                        //if its not a connect four piece, stop checking
                        keepChecking = false;
                    }
                    else //this runs if the piece below is a connect four piece
                    {

                        //define piece below
                        ConnectFourPiece pieceBelow = (ConnectFourPiece)gridData[currentPosition[1]-1, currentPosition[0]];

                        //player check
                        if (pieceBelow.Player1 != player1)
                        {
                            //if they're not the same player's piece, stop checking
                            keepChecking = false;
                        }
                        else //this runs if the piece below is a connect four piece which is of the same player type
                        {
                            piecesInARow++;

                            //add piece to winning moves
                            winningConnectFourPieces.Add(pieceBelow);

                            //set new starting position at the piece below
                            currentPosition = pieceBelow.getPosition();
                        }

                    }
                }

            } while (keepChecking && piecesInARow != 4);

            //check for a win
            if (piecesInARow == 4)
            {
                ConnectFourUpdateWinningMoves(Virtual);
                return true;
            }

            //update startpos back to the last placed piece
            currentPosition = startPosition;

            //reset keepChecking
            keepChecking = true;

            #endregion

            //VERTICAL AXIS CHECKED, NO WIN MEANS CLEAR VARIABLES.
            piecesInARow = 1;
            winningConnectFourPieces.Clear();
            winningConnectFourPieces.Add(piece); //this is the starting piece


            #region LEADING DIAGONAL CHECKS [going (up left) & (down right)]

            do //checking up left first
            {
                //boundary check
                if (currentPosition[1] + 1 > 5 || currentPosition[0] - 1 < 0)
                {
                    keepChecking = false;
                }
                else
                {
                    if (gridData[currentPosition[1] + 1, currentPosition[0] - 1].GetType() != typeof(ConnectFourPiece))
                    {
                        //if its not a connect four piece, stop checking
                        keepChecking = false;
                    }
                    else //this runs if the piece above is a connect four piece
                    {

                        //define piece above
                        ConnectFourPiece pieceAbove = (ConnectFourPiece)gridData[currentPosition[1] + 1, currentPosition[0] - 1];

                        //player check
                        if (pieceAbove.Player1 != player1)
                        {
                            //if they're not the same player's piece, stop checking
                            keepChecking = false;
                        }
                        else //this runs if the piece above is a connect four piece which is of the same player type
                        {
                            piecesInARow++;

                            //add piece to winning moves
                            winningConnectFourPieces.Add(pieceAbove);

                            //set new starting position at the piece above.
                            currentPosition = pieceAbove.getPosition();
                        }

                    }
                }

            } while (keepChecking && piecesInARow != 4);


            //check for a win
            if (piecesInARow == 4)
            {
                ConnectFourUpdateWinningMoves(Virtual);
                return true;
            }

            //update startpos back to the last placed piece
            currentPosition = startPosition;

            //reset keepChecking
            keepChecking = true;


            do //checking down right
            {
                //boundary check
                if (currentPosition[1] - 1 < 0 || currentPosition[0] + 1 > 6)
                {
                    keepChecking = false;
                }
                else
                {
                    if (gridData[currentPosition[1] - 1, currentPosition[0] + 1].GetType() != typeof(ConnectFourPiece))
                    {
                        //if its not a connect four piece, stop checking
                        keepChecking = false;
                    }
                    else //this runs if the piece below is a connect four piece
                    {

                        //define piece below
                        ConnectFourPiece pieceBelow = (ConnectFourPiece)gridData[currentPosition[1] - 1, currentPosition[0] + 1];

                        //player check
                        if (pieceBelow.Player1 != player1)
                        {
                            //if they're not the same player's piece, stop checking
                            keepChecking = false;
                        }
                        else //this runs if the piece below is a connect four piece which is of the same player type
                        {
                            piecesInARow++;

                            //add piece to winning moves
                            winningConnectFourPieces.Add(pieceBelow);

                            //set new starting position at the piece below
                            currentPosition = pieceBelow.getPosition();
                        }

                    }
                }

            } while (keepChecking && piecesInARow != 4);

            //check for a win
            if (piecesInARow == 4)
            {
                ConnectFourUpdateWinningMoves(Virtual);
                return true;
            }

            //update startpos back to the last placed piece
            currentPosition = startPosition;

            //reset keepChecking
            keepChecking = true;

            #endregion

            //LEADING DIAGONAL CHECKED, NO WIN MEANS CLEAR VARIABLES.
            piecesInARow = 1;
            winningConnectFourPieces.Clear();
            winningConnectFourPieces.Add(piece); //this is the starting piece


            #region ALTERNATE DIAGONAL CHECKS [going (up right) & (down left)]
            do //checking up right first
            {
                //boundary check
                if (currentPosition[1] + 1 > 5 || currentPosition[0] + 1 > 6)
                {
                    keepChecking = false;
                }
                else
                {
                    if (gridData[currentPosition[1] + 1, currentPosition[0] + 1].GetType() != typeof(ConnectFourPiece))
                    {
                        //if its not a connect four piece, stop checking
                        keepChecking = false;
                    }
                    else //this runs if the piece above is a connect four piece
                    {

                        //define piece above
                        ConnectFourPiece pieceAbove = (ConnectFourPiece)gridData[currentPosition[1] + 1, currentPosition[0] + 1];

                        //player check
                        if (pieceAbove.Player1 != player1)
                        {
                            //if they're not the same player's piece, stop checking
                            keepChecking = false;
                        }
                        else //this runs if the piece above is a connect four piece which is of the same player type
                        {
                            piecesInARow++;

                            //add piece to winning moves
                            winningConnectFourPieces.Add(pieceAbove);

                            //set new starting position at the piece above.
                            currentPosition = pieceAbove.getPosition();
                        }

                    }
                }

            } while (keepChecking && piecesInARow != 4);


            //check for a win
            if (piecesInARow == 4)
            {
                ConnectFourUpdateWinningMoves(Virtual);
                return true;
            }

            //update startpos back to the last placed piece
            currentPosition = startPosition;

            //reset keepChecking
            keepChecking = true;



            do //checking down left
            {
                //boundary check
                if (currentPosition[1] - 1 < 0 || currentPosition[0] - 1 < 0)
                {
                    keepChecking = false;
                }
                else
                {
                    if (gridData[currentPosition[1] - 1, currentPosition[0] - 1].GetType() != typeof(ConnectFourPiece))
                    {
                        //if its not a connect four piece, stop checking
                        keepChecking = false;
                    }
                    else //this runs if the piece below is a connect four piece
                    {

                        //define piece below
                        ConnectFourPiece pieceBelow = (ConnectFourPiece)gridData[currentPosition[1] - 1, currentPosition[0] - 1];

                        //player check
                        if (pieceBelow.Player1 != player1)
                        {
                            //if they're not the same player's piece, stop checking
                            keepChecking = false;
                        }
                        else //this runs if the piece below is a connect four piece which is of the same player type
                        {
                            piecesInARow++;

                            //add piece to winning moves
                            winningConnectFourPieces.Add(pieceBelow);

                            //set new starting position at the piece below
                            currentPosition = pieceBelow.getPosition();
                        }

                    }
                }

            } while (keepChecking && piecesInARow != 4);

            //check for a win
            if (piecesInARow == 4)
            {
                ConnectFourUpdateWinningMoves(Virtual);
                return true;
            }

            //update startpos back to the last placed piece
            currentPosition = startPosition;

            //reset keepChecking
            keepChecking = true;

            #endregion

            //ALLTERNATE DIAGONAL CHECKED, NO WIN MEANS CLEAR VARIABLES.
            piecesInARow = 1;
            winningConnectFourPieces.Clear();

            //NO WIN HAS OCCURED.
            return false;
        }

        public int BattleshipsWinCheck() //0 = Nothing, 1 = P1 win, 2 = P2 win
        {
            if (BattleshipsSunkPlayer1 == 5)
            {
                return 1;
            }
            else if (BattleshipsSunkPlayer2 == 5)
            {
                return 2;
            }
            else
            {
                return 0;
            }
        }

        //updates winning moves list and adds those to gridData
        private void ConnectFourUpdateWinningMoves(bool Virtual)
        {
            //for AI Moves.
            if (Virtual)
            {
                return;
            }

            //gridData
            object[,] gridData = currentGrid.returnGridData();

            foreach(ConnectFourPiece piece in winningConnectFourPieces)
            {
                //alter bool and update gridData

                int[] pos = piece.getPosition();

                piece.SetWinningRow(true);

                gridData[pos[1], pos[0]] = piece;

            }

            //update gridData
            currentGrid.setGridData(gridData);
        }

        public void ClearPreviousMoves()
        {
            //declare a var for gridData
            object[,] gridData = currentGrid.returnGridData();

            //check if the list is empty - i.e. move 0 occuring, to prevent crashes
            if (PreviousMoveList.Count == 0)
            {
                return;
            }

            if (WhichGame == 0)  //checkers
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
            else if (WhichGame == 1) //connect four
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
                for (int i = 0; i < 6; i++)
                {
                    if (gridData[i, xPos].GetType() == typeof(ConnectFourGridSpace))
                    {
                        //find type of piece in that column
                        ConnectFourGridSpace piece = (ConnectFourGridSpace)gridData[i, xPos];

                        //clear that pieces value
                        piece.PreviousMove = false;

                        //add to gridData
                        gridData[i, xPos] = piece;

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
