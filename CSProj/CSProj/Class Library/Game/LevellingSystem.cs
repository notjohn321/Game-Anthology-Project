using CSProj.Class_Library.Accounts;
using CSProj.Class_Library.Game.UserControls;
using CSProj.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace CSProj.Class_Library.Game
{
    public class LevellingSystem
    {
        private MainWindow main = (MainWindow)Application.Current.MainWindow;

        //returns an int array of EXP gained. 0 = player 1, 1 = player 2.
        public int[] CalculateEXPGainedCheckers(PlayerAccount player1, PlayerAccount player2)
        {
            //get the final griddata
            object[,] gridData = main.gameController.currentGrid.returnGridData();

            //this counts how many pieces remain
            int player1Count = 0;
            int player2Count = 0;

            //this counts how many takes occured
            int player1Takes = 12;
            int player2Takes = 12;

            //get the amount of pieces each player has on the board
            foreach(object piece in gridData)
            {
                //if that object is a checkers piece
                if(piece.GetType() == typeof(CheckersPiece))
                {
                    CheckersPiece Piece_Ch = (CheckersPiece)piece;
                    if (Piece_Ch.Player1)
                    {
                        player1Count++;
                    }
                    else
                    {
                        player2Count++;
                    }
                }
            }

            //find how many takes occured
            player1Takes -= player2Count;
            player2Takes -= player1Count;

            //get the total time taken to run the game
            int timePlayed = main.gameController.currentTimer.getCurrentTime(); 

            //do EXP Calculations
            ///think exponential stuff here, so for example base * e^(variable) to get something. levelling up should take 500 exp for level 1, so perhaps a good range to look at here is to account for that by making the gain like 300?
            ///Then also make it so that level goes up exponentially, and you can then do level^1/(variable) * by all that too to make sure that progression is smooth.
            //sum those points to get an EXP level.

            return -1;
        }
    }
}
