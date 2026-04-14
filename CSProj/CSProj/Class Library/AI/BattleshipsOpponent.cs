using CSProj.Class_Library.Game;
using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace CSProj.Class_Library.AI
{
    public class BattleshipsOpponent : AIOpponent
    {
        MainWindow main;

        //right, left, down, up 
        int[][] directions = { [0, 1], [0, -1], [1, 0], [-1, 0] };
        int directionsChecked = 0;
        int hitsInARow = 1;
        bool directionFound = false;

        public BattleshipsOpponent()
        {
            //define main
            System.Windows.Application.Current.Dispatcher.Invoke(() => { main = (MainWindow)System.Windows.Application.Current.MainWindow; });
        }

        public void PlaceShip(object[,] gridData)
        {
            Random x = new Random();
            Random y = new Random();
            Random orientation = new Random();

            int xPos;
            int yPos;
            bool Rotated = false;

            //index based, so 0 = first ship, 4 = last ship
            int shipsPlacedSuccessfully = 0;
            

            //repeat placing ships until five are placed
            do
            {
                //update gridData
                gridData = main.gameController.currentGrid.returnGridData();

                //pick a random gridspace
                xPos = x.Next(10);
                yPos = y.Next(10);

                BattleshipsGridSpace space = (BattleshipsGridSpace)gridData[yPos,xPos];

                //make sure there's not a piece in there already
                if (!space.containsShip)
                {
                    //pick random orientation
                    switch (orientation.Next(2))
                    {
                        case 0:
                            Rotated = false;
                            break;
                            
                        case 1:
                            Rotated= true;
                            break;
                    }

                    //set rotation
                    main.gameController.BattleshipsRotateClicked = Rotated;

                    //select a piece
                    main.gameController.selectedBattleshipsPiece = main.gameController.BattleshipsPiecesToPlace[shipsPlacedSuccessfully];

                    //try to place a ship
                    if (space.PlaceShipAI())
                    {
                        //if successful, increment variable
                        shipsPlacedSuccessfully++;
                    }
                    

                }


            } while (shipsPlacedSuccessfully != 5);

            //save that into gameController and change scene
            main.gameController.BattleshipsPlayer2PiecePositions = main.gameController.currentGrid.returnGridData();

            //swap turns
            main.gameController.TurnTaken();

            //send the game onto the next gameplay phase
            main.gameController.WhichGame = 3;
            main.navigationServiceEx.Navigate(new Uri("Views/BattleshipsPageTwo.xaml", UriKind.RelativeOrAbsolute));

        }

        public void CarryOutHit()
        {
            //gridData
            object[,] gridData = main.gameController.BattleshipsPlayer1PiecePositions;

            //pick a random gridspace
            Random x = new Random();
            Random y = new Random();

            int xPos = x.Next(10);
            int yPos = y.Next(10);

            int xPosTemp = xPos;
            int yPosTemp = yPos;

            bool otherWay = false;

            //make sure its not been hit yet
            BattleshipsGridSpace space = (BattleshipsGridSpace)gridData[yPos,xPos];

            if (!space.hit)
            {
                //click that space
                if (space.HitSpaceAI()) 
                {
                    //if that resulted in a hit ship

                    //keep going until you run out of missiles
                    while (main.gameController.BattleshipsShotsLeft > 0)
                    {
                        //make sure directionschecked is < 5, since if its > 5 that means all 4 directions didnt result in a hit ship
                        if(directionsChecked > 4) 
                        {
                            //carry out a new hit
                            CarryOutHit();
                            return;
                        }

                        //find new position depending on which direction hasnt been picked yet
                        xPosTemp = xPos + directions[directionsChecked][0];
                        yPosTemp = yPos + directions[directionsChecked][1];

                        //boundary check
                        if(xPosTemp > 9 || xPosTemp < 0 || yPosTemp > 9 || yPosTemp < 0)
                        {
                            directionsChecked++;
                            continue;
                        }

                        //get the space at that position
                        space = (BattleshipsGridSpace)gridData[yPosTemp, xPosTemp];

                        if(directionFound == false) 
                        {
                            //check if its been hit yet
                            if (space.hit && !space.hitShip)
                            {
                                directionsChecked++;
                                continue;
                            }
                            else if (space.hit && space.hitShip)
                            {
                                directionFound = true;
                                hitsInARow++;
                            }
                            else 
                            {
                                //hit it and check if it results in a hit ship
                                if (space.HitSpaceAI())
                                {
                                    directionFound = true;
                                    hitsInARow++;
                                }
                                else
                                {
                                    directionsChecked++;
                                }
                            }
                        }
                        else
                        {
                            //reset temp positions
                            xPosTemp = xPos;
                            yPosTemp = yPos;

                            //once you find the right direction, keep adding that direction to the start pos and keep hitting that
                            for (int i = 0; i < hitsInARow; i++)
                            {
                                //add/minus to the start pos by that direction
                                if (!otherWay)
                                {
                                    xPosTemp += directions[directionsChecked][0];
                                    yPosTemp += directions[directionsChecked][1];
                                }
                                else
                                {
                                    xPosTemp -= directions[directionsChecked][0];
                                    yPosTemp -= directions[directionsChecked][1];

                                }

                                //boundary check
                                if (xPosTemp > 9 || xPosTemp < 0 || yPosTemp > 9 || yPosTemp < 0)
                                {
                                    //change the direction and reset counter
                                    otherWay = true;
                                    xPosTemp = xPos;
                                    yPosTemp = yPos;

                                    i = 0;
                                }
                            }
                            
                            //find that space
                            space = (BattleshipsGridSpace)gridData[yPosTemp, xPosTemp];

                            //hit that space
                            space.HitSpaceAI();
                        }
                    } 
                }

            }


            //update the grid and refresh it
            main.gameController.BattleshipsPlayer2GridData = main.gameController.currentGrid.returnGridData();
            main.gameController.currentGrid.setGridData(main.gameController.BattleshipsPlayer1GridData);

            main.gameController.RemoveFromBattleshipsListView();

            main.gameController.TurnTaken();
        }
    }
}
