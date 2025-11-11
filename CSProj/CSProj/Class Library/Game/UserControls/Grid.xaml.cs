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
    /// Interaction logic for Grid.xaml
    /// </summary>
    public partial class Grid : UserControl
    {
        //game types:
        //-1 = test grid
        //0 = checkers
        //1 = battleships
        //2 = checkers
        private int GameType { get; set; }

        //array that stores whats in each position of the grid
        private GamePiece[][] GridData { get; set; }

        //bounds of the grid
        private int sizeX { get; set; }
        private int sizeY { get; set; }

        public Grid()
        {
            InitializeComponent();
        }

        public void InitializeBoard()
        {

        }

        public void RefreshBoard()
        {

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
