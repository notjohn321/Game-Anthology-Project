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

        Thread currentThread;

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

        public void CarryOutHitThread()
        {
            Thread newThread = new Thread(() => CarryOutHit());
            newThread.SetApartmentState(ApartmentState.STA);

            currentThread = newThread;

            main.gameController.currentTimer.thread = newThread;
            newThread.Start();
        }

        public void CarryOutHit()
        {
            List<BattleshipsGridSpace> PossibleShots = new List<BattleshipsGridSpace>();

            //possible moves
            Application.Current.Dispatcher.Invoke(() => { List<BattleshipsGridSpace> PossibleShots = new List<BattleshipsGridSpace>();  });

            //possible move list full size
            int ListMaxSize = 25;


            //gridData
            object[,] gridData = main.gameController.BattleshipsPlayer1PiecePositions;

            //holds how many ship spaces will be allowed in the possible move list
            //17 is the max amount.
            float ShipSpacesAllowed = 17;

            //used to make sure you only add as many ship spaces as you are allowed.
            int ShipSpacesAdded = 0;

            //biases
            float[] difficultyBias =
            {
                0.20f,    //really easy
                0.35f,    //easy
                0.50f,    //medium
                0.70f,    //hard
                0.85f,    //difficult
                1.0f      //really difficult
            };            

            //update ShipSpacesAllowed
            ShipSpacesAllowed *= difficultyBias[Difficulty];

            //floor that value
            ShipSpacesAllowed = MathF.Floor(ShipSpacesAllowed);
            

            //this gets used if the AI swaps direction with multiple hits
            bool otherWay = false;

            Random x = new Random();
            Random y = new Random();


            //ADD ALL THE ALLOWED SHIP MOVES THAT THE AI CAN GO FOR
            //go through entire gridData
            for (int yValue = 0; yValue < 10; yValue++)
            {
                for(int xValue = 0; xValue < 10; xValue++)
                {
                    //define the object at that position
                    BattleshipsGridSpace DataSpace = (BattleshipsGridSpace)gridData[yValue, xValue];

                    //check if it's a ship in that position
                    if (DataSpace.containsShip)
                    {
                        //make sure that it's not been hit
                        if (!DataSpace.hit)
                        {
                            //check if you can add any more spaces
                            if (ShipSpacesAdded < ShipSpacesAllowed)
                            {
                                //increment value
                                ShipSpacesAdded++;

                                //add this ship shot to possible shots
                                PossibleShots.Add(DataSpace);
                            }
                            else //if you cant add any more ships, stop iteration by setting values to the end
                            {
                                yValue = 10;
                                xValue = 10;
                            }
                        }
                        

                    }
                    
                }
            }

            //FILL THE REMAINING SPOTS OF THE POSSIBLE MOVES LIST WITH RANDOM SHOTS
            for(int i = 0 ; i < ListMaxSize - PossibleShots.Count; i++)
            {
                //pick a random space
                int xPosRandom = x.Next(10);
                int yPosRandom = y.Next(10);

                //make sure its not been hit yet
                BattleshipsGridSpace RandomSpace = (BattleshipsGridSpace)gridData[yPosRandom, xPosRandom];

                if (!RandomSpace.hit)
                {
                    PossibleShots.Add(RandomSpace);
                }
            }


            //pick a random move from the list
            int indexValue = x.Next(ListMaxSize);
            
            //prevents null errors
            if (indexValue == 0)
            {
                indexValue++;
            }

            //define Space
            BattleshipsGridSpace space = (BattleshipsGridSpace)PossibleShots[indexValue];

            int xPos = space.getPosition()[0];
            int yPos = space.getPosition()[1];

            int xPosTemp = xPos;
            int yPosTemp = yPos;    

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


            //currentThread.Join();

            //update the grid and refresh it
            main.gameController.BattleshipsPlayer2GridData = main.gameController.currentGrid.returnGridData();
            main.gameController.currentGrid.setGridData(main.gameController.BattleshipsPlayer1GridData);

            main.gameController.TurnTaken();
        }
    }
}
