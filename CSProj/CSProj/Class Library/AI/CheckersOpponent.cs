using CSProj.Class_Library.Game.UserControls;
using CSProj.Class_Library.Trees;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace CSProj.Class_Library.AI
{
    public class CheckersOpponent : AIOpponent
    {
        private MainWindow main = (MainWindow)Application.Current.MainWindow;
        private CheckersBoardTree boardTree = new CheckersBoardTree();

        public void MovePiece()
        {
            boardTree.GenerateTreeThread(Difficulty);
        }

    }



    

}
