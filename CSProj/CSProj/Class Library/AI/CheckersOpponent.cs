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
        private MainWindow main => (MainWindow)Application.Current.MainWindow;
        private BoardTree boardTree = new BoardTree();
        private int ELO { get; set; }

        private int Difficulty = 0;
        //0 - really easy
        //1 - easy
        //2 - medium
        //3 - hard
        //4 - difficult
        //5 - really difficult

        public void MovePiece()
        {
            boardTree.GenerateTree(Difficulty);
            boardTree.CarryOutBestMove(Difficulty);

        }

        public void setELO(int _Elo)
        {
            ELO = _Elo;
        }

        public int returnELO()
        {
            return ELO;
        }
        public void setDifficulty(int _difficulty)
        {
            Difficulty = _difficulty;
        }
        public void findDifficulty()
        {
            if(ELO < 125)
            {
                Difficulty = 0;
            }
            else if( ELO < 250)
            {
                Difficulty = 1;
            }
            else if(ELO < 500)
            {
                Difficulty = 2;
            } 
            else if (ELO < 700)
            {
                Difficulty = 3;
            }
            else if(ELO < 900)
            {
                Difficulty = 4;
            }
            else
            {
                Difficulty = 5;
            }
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


    

}
