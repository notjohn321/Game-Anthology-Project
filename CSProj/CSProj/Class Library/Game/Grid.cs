using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace CSProj.Class_Library.Game
{
    internal class Grid
    {
        //game types:
        //-1 = test grid
        //0 = checkers
        //1 = battleships
        //2 = checkers
        private int GameType {  get; set; }
        
        //array that stores whats in each position of the grid
        private GamePiece[][] GridData { get; set; }

        //bounds of the grid
        private int sizeX { get; set; }
        private int sizeY { get; set; }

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
