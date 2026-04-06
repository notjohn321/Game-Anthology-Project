using CSProj.Class_Library.Game.UserControls;
using CSProj.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSProj.Class_Library.Game
{
    public class BattleshipsCommands
    {
        private MainWindow main;
        public BattleshipsCommands()
        {
            //define Main
            System.Windows.Application.Current.Dispatcher.Invoke(() => { main = (MainWindow)System.Windows.Application.Current.MainWindow; });
        }
        public void LinkPieces()
        {
            //used to track the starting piece of the iteration
            BattleshipsGridSpace startPiece;

            //size of list
            int listCount = main.gameController.BattleshipsTempGridSpaceList.Count;

            //go through each piece in the gamecontroller list
            for(int i = 0; i < listCount; i++)
            {
                //define start piece
                startPiece = main.gameController.BattleshipsTempGridSpaceList[i];

                //go through all the other pieces and add them to the startPiece's list
                for (int j = 0; j < listCount; j++)
                {
                    //make sure you're not adding the start piece to itself
                    if (main.gameController.BattleshipsTempGridSpaceList[j] != startPiece) 
                    {
                        //add that piece into the startPiece's list
                        startPiece.LinkedSpaces.Add(main.gameController.BattleshipsTempGridSpaceList[j]);
                    } 
                }
            }

            //clear gamecontroller temp list
            main.gameController.BattleshipsTempGridSpaceList.Clear();
        }

        public bool CheckBoundaries(int[] startPos, BattleshipsPiece pieceToPlace)
        {
            int startPosX = startPos[0];
            int startPosY = startPos[1];

            //will add all the X,Y values to this and compare against boundaries
            int testPosX;
            int testPosY;

            //gridData
            object[,] gridData = main.gameController.currentGrid.returnGridData();

            //if rotated
            if (main.gameController.BattleshipsRotateClicked)
            {
                foreach (int[] relativePosition in pieceToPlace.PiecePositionsLinkedListRotated)
                {
                    //find the new pos
                    testPosX = startPosX + relativePosition[0];
                    testPosY = startPosY + relativePosition[1];

                    //boundary checks
                    if(testPosX > 9 || testPosX < 0 || testPosY > 9 || testPosY < 0)
                    {
                        return false;
                    }

                    //piece checks
                    BattleshipsGridSpace space = (BattleshipsGridSpace)gridData[testPosY, testPosX];

                    if (space.containsShip) 
                    {
                        return false;
                    }


                }
            }
            //if not rotated
            else 
            {
                foreach (int[] relativePosition in pieceToPlace.PiecePositionsLinkedList)
                {
                    //find the new pos
                    testPosX = startPosX + relativePosition[0];
                    testPosY = startPosY + relativePosition[1];

                    //boundary checks
                    if (testPosX > 9 || testPosX < 0 || testPosY > 9 || testPosY < 0)
                    {
                        return false;
                    }

                    //piece checks
                    BattleshipsGridSpace space = (BattleshipsGridSpace)gridData[testPosY, testPosX];

                    if (space.containsShip)
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }
}
