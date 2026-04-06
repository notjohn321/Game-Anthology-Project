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
using static System.Net.Mime.MediaTypeNames;

namespace CSProj.Class_Library.Game.UserControls
{
    /// <summary>
    /// Interaction logic for GameGrid.xaml
    /// </summary>
    public partial class GameGrid : UserControl
    {
        //game types:
        //-1 = test grid
        //0 = checkers
        //1 = connect four
        //2 = battleships phase 1
        //3 = battleships phase 2

        private int GameType { get; set; }

        //array that stores whats in each position of the grid
        private object[,] GridData { get; set; }

        //bounds of the grid
        private int sizeX { get; set; }
        private int sizeY { get; set; }

        public GameGrid()
        {
            InitializeComponent();
        }

        public object[,] returnGridData()
        {
            return GridData;
        }

        public void setGridData(object[,] _gridData)
        {
            GridData = _gridData;
        }
        public async Task InitializeBoardAsync(int _sizeX, int _sizeY, int _GameType)
        {
            //make the grid itself
            sizeX = _sizeX;
            sizeY = _sizeY;
            GameType = _GameType;

            //clear the grid [prevents issue in battleships]
            Grid1.ColumnDefinitions.Clear();
            Grid1.RowDefinitions.Clear();

            //makes all the columns in the grid depending on size
            for (int i = 0; i < _sizeX; i++) 
            {
                var col = new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) };
                Grid1.ColumnDefinitions.Add(col);
            }
            //makes all the rows in the grid depending on size
            for (int i = 0; i < _sizeY; i++)
            {
                var col = new RowDefinition() { Height = new GridLength(1, GridUnitType.Star) };
                Grid1.RowDefinitions.Add(col);
            }


            //setup the array that holds data
            GridData = new object[sizeY, sizeX];

            //game dependent initialization
            //sets the GridData 
            switch (GameType)
            {
                case -1: //TEST SCREEN

                    break;
                case 0: //CHECKERS
                    for (int i = 0; i < sizeY; i++)
                    {
                        for (int j = 0; j < sizeX; j++)
                        {
                            //alternates the squares that are coloured or not.
                            bool isWhite = (i + j) % 2 == 1;

                            //puts the correct objects in gridData
                            //These are made as new instances of the class so that they can then be referenced and put into the grid as a UI element.
                            if (isWhite) //is a white square
                            {
                                if (i < 3) //top rows are player 2
                                {
                                    //player 2 piece
                                    GridData[i, j] = new CheckersPiece("Images/Checkers/Player2Piece.png", false, false);
                                }
                                else if (i > 4) //bottom rows are player 1
                                {
                                    //player 1 piece
                                    GridData[i, j] = new CheckersPiece("Images/Checkers/Player1Piece.png", true, false);
                                }
                                else
                                {
                                    //white space
                                    GridData[i, j] = new CheckersGridSpace("Images/Checkers/GridWhite.png", true, false);
                                }
                            }
                            else
                            {
                                //black space
                                GridData[i, j] = new CheckersGridSpace("Images/Checkers/GridBlack.png", false, false);
                            }


                        }
                    }
                    break;

                case 1: //CONNECT FOUR
                    for (int i = 0; i < sizeY; i++)
                    {
                        for (int j = 0; j < sizeX; j++)
                        {
                            GridData[i, j] = new ConnectFourGridSpace("Images/Connect Four/ConnectFourGridBack.png", false, false);
                        }
                    }
                    break;

                case 2: //BATTLESHIPS PHASE 1
                    for (int i = 0; i < sizeY; i++)
                    {
                        for (int j = 0; j < sizeX; j++)
                        {
                            //GridData filled with empty grid spaces
                            BattleshipsGridSpace space = new BattleshipsGridSpace(1,0,false);
                            space.setPosition([j, i]);

                            GridData[i, j] = space;
                        }
                    }
                    break;

                case 3: //BATTLESHIPS PHASE 2
                    for (int i = 0; i < sizeY; i++)
                    {
                        for(int j = 0 ; j < sizeX; j++)
                        {
                            //GridData filled with empty grid spaces
                            BattleshipsGridSpace space = new BattleshipsGridSpace(2,0,false);
                            space.setPosition([j, i]);

                            GridData[i, j] = space;
                        }
                    }
                    break;

                default:
                    break;
            }

            //refreshes the UI to show the pieces.
            await RefreshBoard();
        }

        public async Task RefreshBoard()
        {
            //ensure board is cleared
            Grid1.Children.Clear();

            //go through each column
            for (int i = 0; i < sizeX; i++)
            {
                //go through each row
                for (int j = 0; j < sizeY; j++)
                {

                    //try catch so that it doest crash if the array is empty
                    try
                    {
                        //if its a checkers piece...
                        //[Had to compare types as otherwise the comparison wouldnt work.]
                        if (GridData[j, i].GetType() == typeof(CheckersPiece)) 
                        {
                            //initialize a new piece of that type
                            CheckersPiece piece = (CheckersPiece)GridData[j, i];

                            //check if the piece was previously moved
                            if (piece.PreviousMove)
                            {
                                //if player 1 piece
                                if (piece.Player1)
                                {
                                    //check if promoted
                                    if (piece.Promoted)
                                    {
                                        piece.setIcon("Images/Checkers/Player1PiecePromotedPreviouslyMoved.png");
                                    }
                                    else
                                    {
                                        piece.setIcon("Images/Checkers/Player1PreviouslyMoved.png");
                                    }

                                }
                                else
                                {
                                    //check if promoted
                                    if (piece.Promoted) 
                                    {
                                        piece.setIcon("Images/Checkers/Player2PiecePromotedPreviouslyMoved.png");
                                    }
                                    else
                                    {
                                        piece.setIcon("Images/Checkers/Player2PreviouslyMoved.png");
                                    }
                                    
                                }

                            }
                            else
                            {
                                //check which colour it should be
                                if (piece.Player1)
                                {
                                    //check if its promoted
                                    if (piece.Promoted)
                                    {
                                        piece.setIcon("Images/Checkers/Player1PiecePromoted.png");
                                    }
                                    else
                                    {
                                        piece.setIcon("Images/Checkers/Player1Piece.png");
                                    }
                                    
                                }
                                else
                                {
                                    //check if its promoted
                                    if (piece.Promoted)
                                    {
                                        piece.setIcon("Images/Checkers/Player2PiecePromoted.png");
                                    }
                                    else
                                    {
                                        piece.setIcon("Images/Checkers/Player2Piece.png");
                                    }
                                    
                                }
                            }

                            piece.setPosition(new int[2] { i, j });   //given as X,Y
                            piece.currentGrid = this;
                            

                            //add that piece into the correct rows and columns
                            Grid1.Children.Add(piece);
                            Grid.SetColumn(piece, i);
                            Grid.SetRow(piece, j);

                        }
                        //else if it's a GamePiece
                        else if (GridData[j,i].GetType() == typeof(GamePiece))
                        {
                            //initialize a new piece of that type
                            GamePiece piece = (GamePiece)GridData[j, i];

                            //add that piece into the correct rows and columns
                            Grid1.Children.Add(piece);
                            Grid.SetColumn(piece, i);
                            Grid.SetRow(piece, j);
                        }
                        //else if its a Checkers GridSpace
                        else if (GridData[j,i].GetType() == typeof(CheckersGridSpace))
                        {
                            CheckersGridSpace piece = (CheckersGridSpace)GridData[j,i];


                            if (piece.Highlighted)
                            {
                                piece.setIcon("Images/Checkers/GridWhiteHighlighted.png");
                            }
                            else if(!piece.Highlighted && piece.White)
                            {
                                piece.setIcon("Images/Checkers/GridWhite.png");
                            }

                            if (piece.PreviousMove && !piece.Highlighted)
                            {
                                piece.setIcon("Images/Checkers/GridWhitePreviouslyMoved.png");
                            }

                            piece.setPosition(new int[2] { i, j });   //given as X,Y
                            piece.currentGrid = this;

                            Grid1.Children.Add(piece);
                            Grid.SetColumn(piece, i);
                            Grid.SetRow(piece, j);
                        }
                        //else if its a Connect Four Piece
                        else if(GridData[j, i].GetType() == typeof(ConnectFourPiece))
                        {
                            //define a ConnectFourPiece
                            ConnectFourPiece piece = (ConnectFourPiece)GridData[j,i];

                            if (piece.Highlighted && piece.Player1)
                            {
                                piece.setIcon("Images/Connect Four/ConnectFourPlayer1Highlighted.png");
                            }
                            else if(piece.Highlighted && !piece.Player1)
                            {
                                piece.setIcon("Images/Connect Four/ConnectFourPlayer2Highlighted.png");
                            }
                            else if (piece.WinningRow && piece.Player1)
                            {
                                piece.setIcon("Images/Connect Four/ConnectFourPlayer1WinningPiece.png");
                            }
                            else if (piece.WinningRow && !piece.Player1)
                            {
                                piece.setIcon("Images/Connect Four/ConnectFourPlayer2WinningPiece.png");
                            }
                            else if (piece.PreviousMove && piece.Player1)
                            {
                                piece.setIcon("Images/Connect Four/ConnectFourPlayer1PreviousMove.png");
                            }
                            else if (piece.PreviousMove && !piece.Player1)
                            {
                                piece.setIcon("Images/Connect Four/ConnectFourPlayer2PreviousMove.png");
                            }
                            else if (piece.Player1)
                            {
                                piece.setIcon("Images/Connect Four/ConnectFourPlayer1.png");
                            }
                            else if (!piece.Player1)
                            {
                                piece.setIcon("Images/Connect Four/ConnectFourPlayer2.png");
                            }

                            //set position
                            piece.setPosition(new int[2] { i, j });   //given as X,Y
                            
                            //add that piece into the correct rows and columns
                            Grid1.Children.Add(piece);
                            Grid.SetColumn(piece, i);
                            Grid.SetRow(piece, j);
                        }
                        //else if its a Connect Four Grid Space
                        else if (GridData[j,i].GetType() == typeof(ConnectFourGridSpace))
                        {
                            ConnectFourGridSpace piece = (ConnectFourGridSpace)GridData[j,i];

                            if (piece.PreviousMove && !piece.Highlighted)
                            {
                                piece.setIcon("Images/Connect Four/ConnectFourGridBackPreviousMove.png");
                            }
                            else if(piece.PreviousMove && piece.Highlighted)
                            {
                                piece.setIcon("Images/Connect Four/ConnectFourGridBackPreviousMoveHighlighted.png");
                            }
                            else if (piece.Highlighted)
                            {
                                piece.setIcon("Images/Connect Four/ConnectFourGridBackHighlighted.png");
                            }
                            else
                            {
                                piece.setIcon("Images/Connect Four/ConnectFourGridBack.png");
                            }

                            //set position
                            piece.setPosition(new int[2] { i, j });   //given as X,Y

                            //add that piece into the correct rows and columns
                            Grid1.Children.Add(piece);
                            Grid.SetColumn(piece, i);
                            Grid.SetRow(piece, j);
                        }
                        //else if its a Battleships Grid Space
                        else if (GridData[j,i].GetType() == typeof(BattleshipsGridSpace))
                        {
                            //define that piece
                            BattleshipsGridSpace space = (BattleshipsGridSpace)GridData[j,i];

                            if(space.whichPhase == 1) //phase one initialization
                            {
                                switch (space.whichColour)  //alters image depending on what colour its set as.
                                {
                                    case 0:
                                        space.setIcon("Images/Battleships/BattleshipsBack.png");
                                        break;
                                    case 1:
                                        space.setIcon("Images/Battleships/BattleshipsGridPiece1.png");
                                        break;
                                    case 2:
                                        space.setIcon("Images/Battleships/BattleshipsGridPiece2.png");
                                        break;
                                    case 3:
                                        space.setIcon("Images/Battleships/BattleshipsGridPiece3.png");
                                        break;
                                    case 4:
                                        space.setIcon("Images/Battleships/BattleshipsGridPiece4.png");
                                        break;
                                    case 5:
                                        space.setIcon("Images/Battleships/BattleshipsGridPiece5.png");
                                        break;
                                }
                            }
                            else if(space.whichPhase == 2)
                            {
                                if (space.sunk)
                                {
                                    space.setIcon("Images/Battleships/BattleshipsSunk.png");
                                }
                                else if (space.hitShip)
                                {
                                    space.setIcon("Images/Battleships/BattleshipsHit.png");
                                }
                                else if (space.hit) 
                                {
                                    space.setIcon("Images/Battleships/BattleshipsMiss.png");
                                }
                                else
                                {
                                    space.setIcon("Images/Battleships/BattleshipsBack.png");
                                }
                            }

                            space.setPosition(new int[2] { i, j });   //given as X,Y

                            //add that piece into the correct rows and columns
                            Grid1.Children.Add(space);
                            Grid.SetColumn(space, i);
                            Grid.SetRow(space, j);

                        }
                        //testing
                        else if (GridData[j,i] == null)
                        {
                            MessageBox.Show("yep its messing up here");
                        }

                    }
                    catch
                    {
                        MessageBox.Show("one of your image URLs is wrong.");
                    }

                    

                    


                }
            }
        }

        //battleships exclusive
        public void PlaceShip()
        {

        }
    }
}
