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
        public int whichPhase { get; set; }

        //defines the colour of the piece
        public int whichColour { get; set; } = 0;
        //0 = background
        //1 = ...

        //desides whether to contain a ship
        public bool containsShip = false;

        //contains all the other grid spaces that contain the same ship spaces
        public List<BattleshipsGridSpace> LinkedSpaces = new List<BattleshipsGridSpace>();

        //battleships commands
        private BattleshipsCommands battleshipsCommands = new BattleshipsCommands();

        //main
        private MainWindow main;
        public BattleshipsGridSpace(int _whichPhase, int _whichColour, bool _containsShip)
        {
            //define Main
            System.Windows.Application.Current.Dispatcher.Invoke(() => { main = (MainWindow)System.Windows.Application.Current.MainWindow; });

            whichPhase = _whichPhase;
            whichColour = _whichColour;
            containsShip = _containsShip;


        }

        public override void ClickedPiece(object sender, MouseButtonEventArgs e)
        {
            switch(whichPhase)
            {
                case 1:    //phase one, clicking to add pieces to the grid

                    if (!containsShip)  //placing piece
                    {
                        //check if a piece is selected
                        if(main.gameController.selectedBattleshipsPiece == null) 
                        {
                            return;
                        }

                        //define gridData
                        object[,] gridData = main.gameController.currentGrid.returnGridData();

                        //define the selectedPiece
                        BattleshipsPiece SelectedPiece = main.gameController.selectedBattleshipsPiece;

                        //start position
                        int[] startPos = getPosition();       //[in x-y coordinates]

                        int startPosX = startPos[0];
                        int startPosY = startPos[1];

                        //check if you can place a piece
                        if (battleshipsCommands.CheckBoundaries(startPos, SelectedPiece) == false)
                        {
                            //return since you can't place the piece
                            return;
                        }

                        //add this piece into the temp list in gameController
                        main.gameController.BattleshipsTempGridSpaceList.Add(this);

                        //checking if the piece is rotated or not
                        if (main.gameController.BattleshipsRotateClicked)
                        {
                            //go through each relative position 
                            foreach (int[] BattleshipsSpacePos in SelectedPiece.PiecePositionsLinkedListRotated)
                            {
                                //define position of where to place piece
                                int relativePosX = BattleshipsSpacePos[0];
                                int relativePosY = BattleshipsSpacePos[1];

                                int newPosX = relativePosX + startPosX;
                                int newPosY = relativePosY + startPosY;

                                //add a piece into that gridSpace
                                BattleshipsGridSpace SpaceWithShip = new BattleshipsGridSpace(1, SelectedPiece.whichColour, true);
                                SpaceWithShip.setPosition([newPosX, newPosY]);

                                //add into gridData
                                gridData[newPosY, newPosX] = SpaceWithShip;

                                //add this new space into gameControllers temp list
                                main.gameController.BattleshipsTempGridSpaceList.Add(SpaceWithShip);
                            }
                        }
                        else  //NOT ROTATED
                        {
                            //go through each relative position 
                            foreach (int[] BattleshipsSpacePos in SelectedPiece.PiecePositionsLinkedList)
                            {
                                //define position of where to place piece
                                int relativePosX = BattleshipsSpacePos[0];
                                int relativePosY = BattleshipsSpacePos[1];

                                int newPosX = relativePosX + startPosX;
                                int newPosY = relativePosY + startPosY;

                                //add a piece into that gridSpace
                                BattleshipsGridSpace SpaceWithShip = new BattleshipsGridSpace(1, SelectedPiece.whichColour, true);
                                SpaceWithShip.setPosition([newPosX, newPosY]);

                                //add into gridData
                                gridData[newPosY, newPosX] = SpaceWithShip;

                                //add this new space into gameControllers temp list
                                main.gameController.BattleshipsTempGridSpaceList.Add(SpaceWithShip);
                            }
                        }

                        //if no piece is selected just return.
                        if(main.gameController.selectedBattleshipsPiece == null)
                        {
                            return;
                        }

                        //link all of the gridspaces with eachother via BattleshipsCommands
                        battleshipsCommands.LinkPieces();

                        //place a piece
                        main.gameController.BattleshipPiecesPlacedOnBoard += 1;

                        //hide the selected piece
                        main.gameController.selectedBattleshipsPiece.Visibility = Visibility.Hidden;

                        //unhighlight it
                        main.gameController.selectedBattleshipsPiece.Highlighted = false;
                        main.gameController.selectedBattleshipsPiece.setIcon(main.gameController.selectedBattleshipsPiece.NormalImage);

                        //deselect it
                        main.gameController.selectedBattleshipsPiece = null;

                        
                        
                    }
                    else //picking piece back up
                    {
                        //SHOWING BIG PIECE AGAIN
                        //find out which piece got picked up by using WhichColour
                        foreach(BattleshipsPiece piece in main.gameController.BattleshipsPiecesToPlace)
                        { 
                            //check if colour matches
                            if(this.whichColour == piece.whichColour)
                            {
                                //show it again
                                piece.Visibility = Visibility.Visible;

                                //if a piece was selected
                                if(main.gameController.selectedBattleshipsPiece != null) 
                                {
                                    //deselect the last piece
                                    main.gameController.selectedBattleshipsPiece.Highlighted = false;
                                    main.gameController.selectedBattleshipsPiece.setIcon(main.gameController.selectedBattleshipsPiece.NormalImage);
                                }

                                //select it
                                piece.Highlighted = true;
                                piece.setIcon(piece.HighlightedImage);

                                main.gameController.selectedBattleshipsPiece = piece;
                            }    
                        }

                        //REMOVING PIECE FROM GRID
                        foreach (BattleshipsGridSpace space in LinkedSpaces)
                        {
                            //remove that piece
                            space.whichColour = 0;
                            space.containsShip = false;
                            space.LinkedSpaces.Clear();
                        }

                        //remove this piece
                        this.whichColour = 0;
                        this.containsShip = false;
                        this.LinkedSpaces.Clear();

                        //clear gamecontroller temp list
                        main.gameController.BattleshipsTempGridSpaceList.Clear();

                        //remove a piece
                        main.gameController.BattleshipPiecesPlacedOnBoard -= 1;
                    }

                    //refresh the grid
                    main.gameController.currentGrid.RefreshBoard();

                    break;
                case 2:    //phase two, clicking checks if there's a ship
                    
                    break;
                default:
                    MessageBox.Show("Phase not set correctly.");
                    break;
            }
        }


    }
}
