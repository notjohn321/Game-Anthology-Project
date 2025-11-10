using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace CSProj.Class_Library.Game
{
    internal class GamePiece
    {
        //attributes
        private Image Icon { get; set; }
        private int[][] Position {  get; set; }

        //on click method
        public void ClickedPiece()
        {
            
        }


        //constructors and get / set commands
        public GamePiece() { }

        public GamePiece(Image icon, int[][] position)
        {
            Icon=icon;
            Position=position;
        }

        public int[][] getPosition()
        {
            return Position;
        }

        public void setPosition(int[][] newPos)
        {
            Position = newPos;
        }

        public void setIcon(Image newIcon)
        {
            Icon = newIcon;
        }

    }
}
