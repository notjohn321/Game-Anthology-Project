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

        public void CheckSink(BattleshipsGridSpace startSpace, bool Player1)
        {
            //gridData
            object[,] gridData = main.gameController.currentGrid.returnGridData();


            //player's data
            object[,] playerGrid;

            if (Player1)
            {
                playerGrid = main.gameController.BattleshipsPlayer2PiecePositions;
            }
            else
            {
                playerGrid = main.gameController.BattleshipsPlayer1PiecePositions;
            }

            //find the corresponding startPos in PlayerPiecePositions
            int[] pos = startSpace.getPosition();
            int posX = pos[0];
            int posY = pos[1];

            BattleshipsGridSpace correspondingGridSpace = (BattleshipsGridSpace)playerGrid[posY,posX];

            //get all the linked spaced
            List<BattleshipsGridSpace> linkedSpaces = correspondingGridSpace.LinkedSpaces;

            //variable for iteration
            bool AllHit = true;

            //check if each space has been hit
            foreach (BattleshipsGridSpace space in linkedSpaces)
            {
                //find position
                int[] spacePos = space.getPosition();
                int spacePosX = spacePos[0];
                int spacePosY = spacePos[1];

                //find the PlayerGrid equivalent
                BattleshipsGridSpace playerGridSpace = (BattleshipsGridSpace)playerGrid[spacePosY, spacePosX];

                //compare against the PlayerGrid equivalent
                if (playerGridSpace.hitShip == false) 
                {
                    AllHit = false;
                }
            }

            if (AllHit) 
            { 
                //go through each space and set it to sunk
                foreach(BattleshipsGridSpace space in linkedSpaces) 
                {
                    //find position
                    pos = space.getPosition();
                    posX = pos[0];
                    posY = pos[1];

                    //find the GridData equivalent
                    BattleshipsGridSpace GridSpace = (BattleshipsGridSpace)gridData[posY,posX];

                    //update sink variable
                    GridSpace.sunk = true;

                    //update gridData
                    gridData[posY, posX] = GridSpace;

                }

                //increment number of sunk ships for the corresponding player
                if (Player1)
                {
                    main.gameController.BattleshipsSunkPlayer1 += 1;
                }
                else
                {
                    main.gameController.BattleshipsSunkPlayer2 += 1;
                }

                //update the value of the clicked piece
                pos = startSpace.getPosition();
                posX = pos[0];
                posY = pos[1];

                startSpace.sunk = true;
                startSpace.hit = true;
                startSpace.hitShip = true;

                //save to gridData
                gridData[posY, posX] = startSpace;
            }

            //update gridData in gameController
            main.gameController.currentGrid.setGridData(gridData);

        }

    }
}
