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
    public class CheckersOpponent()
    {
        private MainWindow main = (MainWindow)Application.Current.MainWindow;
        private BoardTree boardTree = new BoardTree();

        public void MovePiece()
        {
            boardTree.GenerateTree();
            boardTree.CarryOutBestMove();
            main.gameController.TurnTaken();
        }
    }

    //-previous move needs to be set to true for the things
    //-remainder gets marked as yes, and it adds a space inbetween even though its not a jump????
    
    //each game variable has its own score attatched to it
    //this will then be used to give each board a Score
    //this score will be used to determine which board / move to go with
    //after that, the bot will try and predict the players next move
    //then it will do number 2 onwards until its depth is reached and the best moves have been picked
    //we using search trees
    //alpha beta pruning

    //i could potentially try using a simplified griddata with only numbers, that would make comparisons and scoring really easy

    

}
