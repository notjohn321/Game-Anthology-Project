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
    /// Interaction logic for GameGrid.xaml
    /// </summary>
    public partial class GameGrid : UserControl
    {
        //game types:
        //-1 = test grid
        //0 = checkers
        //1 = battleships
        //2 = checkers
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

        public void InitializeBoard(int _sizeX, int _sizeY, int _GameType)
        {
            //make the grid itself
            sizeX = _sizeX;
            sizeY = _sizeY;
            GameType = _GameType;

            for (int i = 0; i < _sizeX; i++)
            {
                var col = new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) };
                Grid1.ColumnDefinitions.Add(col);
            }
            for (int i = 0; i < _sizeY; i++)
            {
                var col = new RowDefinition() { Height = new GridLength(1, GridUnitType.Star) };
                Grid1.RowDefinitions.Add(col);
            }

            //game dependent initialization
            //sets the GridData 
            switch (GameType)
            {
                case -1:
                    GridData = new object[sizeY, sizeX];
                    CheckersPiece checker = new CheckersPiece();
                    GamePiece piece = new GamePiece();

                    piece.setIcon("H:\\19NLub-gtihub\\CSProject\\CSProj\\CSProj\\Images\\iconTest.png");
                    checker.setIcon("H:\\19NLub-gtihub\\CSProject\\CSProj\\CSProj\\Images\\iconTest2.png");

                    GridData[0, 2] = piece;
                    GridData[1, 3] = checker;

                    RefreshBoard();

                    break;
            }
        }

        public void RefreshBoard()
        {
            for (int i = 0; i < sizeX; i++)
            {
                for (int j = 0; j < sizeY; j++)
                {
                    try
                    {
                        if (GridData[j, i].GetType() == typeof(CheckersPiece)) //if its a checkers piece
                        {
                            CheckersPiece piece = new CheckersPiece();
                            Grid.SetColumn(piece, i);
                            Grid.SetRow(piece, j);
                        }
                    }
                    catch
                    {

                    }

                    

                    


                }
            }
        }

        public void HighlightValidMoves()
        {

        }

        //battleships exclusive
        public void PlaceShip()
        {

        }
    }
}
