using CSProj.Class_Library.Game.UserControls;
using System;
using System.Collections.Generic;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace CSProj.Class_Library.Game
{
    public class BattleshipsGridSpace : GamePiece
    {
        //changes the way it acts depending on whether its in phase one or phase two of the game
        int whichPhase { get; set; }

        //defines the colour of the piece
        int whichColour { get; set; } = 0;
        //0 = background
        //1 = ...

        //desides whether to contain a ship
        bool containsShip = false;

        //main
        private MainWindow main;
        public BattleshipsGridSpace()
        {
            //define Main
            System.Windows.Application.Current.Dispatcher.Invoke(() => { main = (MainWindow)System.Windows.Application.Current.MainWindow; });
        }

        public override void ClickedPiece(object sender, MouseButtonEventArgs e)
        {
            switch(whichPhase)
            {
                case 1:    //phase one, clicking to add pieces to the grid

                    if (!containsShip)  //placing piece
                    {
                        //define gridData
                        object[,] gridData = main.gameController.currentGrid.returnGridData();

                        //define the selectedPiece
                        BattleshipsPiece SelectedPiece = main.gameController.selectedBattleshipsPiece;

                        //start position
                        int[] startPos = getPosition();       //[in x-y coordinates]

                        int startPosX = startPos[0];
                        int startPosY = startPos[1];

                        //go through each relative position 
                        foreach (int[] BattleshipsSpacePos in SelectedPiece.PiecePositionsLinkedList)
                        {
                            //define position of where to place piece
                            int relativePosX = BattleshipsSpacePos[0];
                            int relativePosY = BattleshipsSpacePos[1];

                            int newPosX = relativePosX + startPosX;
                            int newPosY = relativePosY + startPosY;

                            //add a piece into that gridSpace
                            BattleshipsGridSpace SpaceWithShip = new BattleshipsGridSpace();
                            SpaceWithShip.setPosition([newPosX, newPosY]);
                            SpaceWithShip.whichColour = SelectedPiece.whichColour;
                            SpaceWithShip.whichPhase = 1;
                            SpaceWithShip.containsShip = true;

                            //add into gridData
                            gridData[newPosY, newPosX] = SpaceWithShip;

                        }

                        //place a piece
                        main.gameController.BattleshipPiecesPlacedOnBoard += 1;
                    }

                    //refresh the grid
                    main.gameController.currentGrid.RefreshBoard();

                    break;
                default:
                    MessageBox.Show("Phase not set correctly.");
                    break;
            }
        }

    }
}
