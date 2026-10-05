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
        private MainWindow main;

        public LevellingSystem(MainWindow _main)
        {
            main = _main;
        }

        //returns an int array of EXP gained. 0 = player 1, 1 = player 2.
        public int[] CalculateEXPGainedCheckers()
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

            //-------EXP Calculations
            double expGainedP1 = 50;
            double expGainedP2 = 50;
            double expFromTime = ConvertTimeToEXP();


            //multiply by the pieces each player took
            expGainedP1 *= player1Takes;
            expGainedP2 *= player2Takes;

            //divide by the pieces each player lost
            //make sure its not at zero
            if(player2Takes > 0)
            {
                expGainedP1 /= player2Takes;
            }
            //same logic for other player
            if (player1Takes > 0)
            {
                expGainedP2 /= player1Takes;
            }

            //if any of the players took 12 [aka won] they get more EXP
            if (player1Takes == 12)
            {
                expGainedP1 += 200;
            }
            else if (player2Takes == 12)
            {
                expGainedP2 += 200;
            }

            expGainedP1 += expFromTime;
            expGainedP2 += expFromTime;


            //floor the exp to get a clean value that can be casted to int
            expGainedP1 = Math.Floor(expGainedP1);
            expGainedP2 = Math.Floor(expGainedP2);


            //define the output and return it.
            int[] returnData = new int[2];
            returnData[0] = (int)expGainedP1;
            returnData[1] = (int)expGainedP2;


            return returnData;
        }

        public int[] CalculateEXPGainedConnectFour(bool Player1Won)
        {
            //get the final griddata
            object[,] gridData = main.gameController.currentGrid.returnGridData();

            //this counts how many pieces are on the board
            int player1Count = 0;
            int player2Count = 0;
            int totalMoves = 0;

            //get the amount of pieces each player has on the board
            foreach (object piece in gridData)
            {
                //if that object is a checkers piece
                if (piece.GetType() == typeof(ConnectFourPiece))
                {
                    ConnectFourPiece Piece_c4 = (ConnectFourPiece)piece;
                    if (Piece_c4.Player1)
                    {
                        player1Count++;
                    }
                    else
                    {
                        player2Count++;
                    }
                    totalMoves++;
                }
            }

            //-------EXP Calculations
            double expGainedP1 = 50;
            double expGainedP2 = 50;
            double expFromTime = ConvertTimeToEXP();

            expGainedP1 *= player1Count;
            expGainedP1 /= totalMoves;

            expGainedP2 *= player2Count;
            expGainedP2 /= totalMoves;

            //whichever player won ends up getting more EXP
            if (Player1Won)
            {
                expGainedP1 += 200;
            }
            else 
            {
                expGainedP2 += 200;
            }

            expGainedP1 += expFromTime;
            expGainedP2 += expFromTime;

            //floor the exp to get a clean value that can be casted to int
            expGainedP1 = Math.Floor(expGainedP1);
            expGainedP2 = Math.Floor(expGainedP2);

            //define the output and return it.
            int[] returnData = new int[2];
            returnData[0] = (int)expGainedP1;
            returnData[1] = (int)expGainedP2;

            return returnData;
        }

        public int[] CalculateEXPGainedBattleships(bool Player1Won) 
        {
            //-------EXP Calculations
            double expGainedP1 = 50;
            double expGainedP2 = 50;
            double expFromTime = ConvertTimeToEXP();


            //whichever player won ends up getting more EXP
            if (Player1Won)
            {
                expGainedP1 += 200;
            }
            else
            {
                expGainedP2 += 200;
            }

            expGainedP1 += expFromTime;
            expGainedP2 += expFromTime;

            //floor the exp to get a clean value that can be casted to int
            expGainedP1 = Math.Floor(expGainedP1);
            expGainedP2 = Math.Floor(expGainedP2);

            //define the output and return it.
            int[] returnData = new int[2];
            returnData[0] = (int)expGainedP1;
            returnData[1] = (int)expGainedP2;

            return returnData;
        }

        //returns an int array containing Level [index 0] and remainder of exp [index 1]
        public int[] ConvertToLevel(int totalEXP)
        {
            int expRequiredForNextLevel = 500;
            int levelToReturn = 1;

            //keeps going until the exp required for the next level is bigger than the total exp.
            while (totalEXP - expRequiredForNextLevel > 0)
            {
                //decrease total EXP
                totalEXP -= expRequiredForNextLevel;

                //increment level
                levelToReturn++;

                //find the exp required for the next level, floors it and then converts to INT.
                expRequiredForNextLevel = (int)Math.Floor(Math.Pow(expRequiredForNextLevel, 1.055));

            }
            


            return [levelToReturn, totalEXP];
        }

        //find out exp gain from the time played
        //in form 0.005x^2  where x is the time.
        public double ConvertTimeToEXP()
        {
            double expFromTime;

            //get the total time taken to run the game
            int timePlayed = main.gameController.currentTimer.getCurrentTime();

            expFromTime = timePlayed * timePlayed;
            expFromTime *= 0.005;

            return expFromTime;
        }
    }
}
