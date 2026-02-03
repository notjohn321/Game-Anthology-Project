using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using CSProj.Views;
using System.Security.Cryptography.X509Certificates;

namespace CSProj.Class_Library.Game.UserControls
{
    public partial class CheckersPiece : GamePiece
    {

        //attributes and constructor
        public bool Player1 { get; set; }
        public bool Promoted { get; set; } = false;
        public bool Selected { get; set; } = false;
        private string Path { get; set; }

        //movement logic
        public GameGrid currentGrid { get; set; }
        private object[,] gridData { get; set; }
        
        private List<GridSpace> validMoves = new List<GridSpace>();


        public MainWindow main => (MainWindow)Application.Current.MainWindow;        
        
        public CheckersPiece(string _path, bool _Player1,bool _Highlighted)
        {
            InitializeComponent();

            Path = _path;
            setIcon(Path);

            Player1 = _Player1;
            Highlighted = _Highlighted;
        }

        //methods
        //Will show the highlighted spots depending on what moves are valid 
        public override void ClickedPiece(object sender, MouseButtonEventArgs e)
        {

            //check if there is a double move occuring
            if (main.gameController.DoubleMove)
            {
                return;
            }

            //if the piece is not selected
            if (!Selected)
            {
                //if there is another piece selected, clear valid moves, refresh board, then continue with logic.
                if (main.gameController.getSelectedCheckersPiece() != null)
                {
                    //deselect that piece
                    main.gameController.getSelectedCheckersPiece().Selected = false;

                    //clear that pieces valid moves and update the gameController
                    main.gameController.getSelectedCheckersPiece().ClearValidMoves();
                    main.gameController.setValidMoves(validMoves);

                    //refresh visuals
                    main.gameController.currentGrid.RefreshBoard();

                }

                //if the players turn in gameController and this pieces player is the same, then they are the same, and should be allowed to be moved.
                if (main.gameController.ReturnIfPlayer1Turn() == Player1)
                {
 
                    FindValidMoves(0, getPosition());
                    main.gameController.setSelectedCheckersPiece(this);
                    Selected = true;

                }
                else
                {
                    MessageBox.Show("NOT your piece.");
                    Selected = false;

                }

            }
            else //if the piece IS selected, then deselect it and clear the visuals.
            {
                ClearValidMoves();
                main.gameController.setSelectedCheckersPiece(null);
                Selected = false;
            }

            main.gameController.currentGrid.RefreshBoard();

            main.gameController.setValidMoves(validMoves);

        }

        //finds the valid grid spaces
        public void FindValidMoves(int depth, int[] pos, bool simulateOnly = false, object[,]? gridData = null)
        {

            //get current grid data
            if (!simulateOnly)
            {
                gridData = main.gameController.currentGrid.returnGridData();
            }
            
            
            


            if ((!Player1 && Promoted) || Player1) // Player 2 Promoted OR player 1, check upwards
            {
                //is Top Left occupied? [if statement runs if No] [first checks if pos values are within bounds]
                if (!(pos[1]-1 < 0 || pos[1]-1 > 7 || pos[0]-1 < 0 || pos[0]-1 > 7))
                {
                    if (gridData[pos[1]-1, pos[0]-1].GetType() != typeof(CheckersPiece))
                    {
                        if (depth == 0)
                        {
                            //set highlighted and add back into gridData
                            GridSpace space = (GridSpace)gridData[pos[1]-1, pos[0]-1];

                            //check simulation
                            if (!simulateOnly)
                            {
                                space.Highlighted = true;
                                gridData[pos[1] - 1, pos[0] - 1] = space;
                            }


                            //add move to valid move list
                            validMoves.Add(space);

                        }
                    }
                    //is Top Left of that occupied? [if statement runs if No] [checks if pos values are within bounds]
                    else if (!(pos[1]-2 < 0 || pos[1]-2>7 || pos[0]-2 < 0 || pos[0]-2 > 7) && (gridData[pos[1] - 2, pos[0]-2].GetType() != typeof(CheckersPiece)))
                    {
                        //if its not your piece then add to valid moves
                        if (((CheckersPiece)gridData[pos[1]-1, pos[0]-1]).Player1 != this.Player1)
                        {
                            //set highlighted and add back into gridData
                            GridSpace space = (GridSpace)gridData[pos[1]-2, pos[0]-2];

                            //check simulation
                            if (!simulateOnly)
                            {
                                space.Highlighted = true;
                                gridData[pos[1] - 2, pos[0] - 2] = space;
                            }

                            //add move to valid move list
                            validMoves.Add(space);

                        }

                    }
                }

                if (!(pos[1]-1 < 0 || pos[1]-1 > 7 || pos[0]+1 < 0 || pos[0]+1 > 7))
                {
                    //is Top Right occupied?
                    if (gridData[pos[1]-1, pos[0]+1].GetType() != typeof(CheckersPiece))
                    {
                        if (depth==0)
                        {
                            //set highlighted and add back into gridData
                            GridSpace space = (GridSpace)gridData[pos[1]-1, pos[0]+1];

                            //check simulation
                            if (!simulateOnly)
                            {
                                space.Highlighted = true;
                                gridData[pos[1] - 1, pos[0] + 1] = space;
                            }


                            //add move to valid move list
                            validMoves.Add(space);
                        }
                    }
                    //is Top Right of that occupied?
                    else if (!(pos[1]-2 < 0 || pos[1]-2>7 || pos[0]+2 < 0 || pos[0]+2 > 7) && gridData[pos[1]-2, pos[0]+2].GetType() != typeof(CheckersPiece))
                    {
                        //if its not your piece then add to valid moves
                        if (((CheckersPiece)gridData[pos[1]-1, pos[0]+1]).Player1 != this.Player1)
                        {
                            //set highlighted and add back into gridData
                            GridSpace space = (GridSpace)gridData[pos[1]-2, pos[0]+2];

                            //check simulation
                            if (!simulateOnly)
                            {
                                space.Highlighted = true;
                                gridData[pos[1] - 2, pos[0] + 2] = space;
                            }


                            //add move to valid move list
                            validMoves.Add(space);

                        }

                    }
                }
            }
            if((Player1 && Promoted) || !Player1) //Player 1 Promoted OR player 2, check downwards
            {
                //is Bottom Left occupied? [if statement runs if No] [first checks if pos values are within bounds]
                if (!(pos[1]+1 < 0 || pos[1]+1 > 7 || pos[0]-1 < 0 || pos[0]-1 > 7))
                {
                    if (gridData[pos[1]+1, pos[0]-1].GetType() != typeof(CheckersPiece))
                    {
                        if (depth == 0)
                        {
                            //set highlighted and add back into gridData
                            GridSpace space = (GridSpace)gridData[pos[1]+1, pos[0]-1];

                            //check simulation
                            if (!simulateOnly)
                            {
                                space.Highlighted = true;
                                gridData[pos[1] + 1, pos[0] - 1] = space;
                            }

                            //add move to valid move list
                            validMoves.Add(space);
                        }
                    }
                    //is Top Left of that occupied? [if statement runs if No] [checks if pos values are within bounds]
                    else if (!(pos[1]+2 < 0 || pos[1]+2>7 || pos[0]-2 < 0 || pos[0]-2 > 7) && (gridData[pos[1] + 2, pos[0]-2].GetType() != typeof(CheckersPiece)))
                    {
                        //if its not your piece then add to valid moves
                        if (((CheckersPiece)gridData[pos[1]+1, pos[0]-1]).Player1 != this.Player1)
                        {
                            //set highlighted and add back into gridData
                            GridSpace space = (GridSpace)gridData[pos[1]+2, pos[0]-2];

                            //check simulation
                            if (!simulateOnly)
                            {
                                space.Highlighted = true;
                                gridData[pos[1] + 2, pos[0] - 2] = space;

                            }

                            //add move to valid move list
                            validMoves.Add(space);

                        }

                    }
                }

                if (!(pos[1]+1 < 0 || pos[1]+1 > 7 || pos[0]+1 < 0 || pos[0]+1 > 7))
                {
                    //is Top Right occupied?
                    if (gridData[pos[1] + 1, pos[0]+1].GetType() != typeof(CheckersPiece))
                    {
                        if (depth==0)
                        {
                            //set highlighted and add back into gridData
                            GridSpace space = (GridSpace)gridData[pos[1]+1, pos[0]+1];

                            //check simulation
                            if (!simulateOnly)
                            {
                                space.Highlighted = true;
                                gridData[pos[1] + 1, pos[0] + 1] = space;
                            }


                            //add move to valid move list
                            validMoves.Add(space);
                        }
                    }
                    //is Top Right of that occupied?
                    else if (!(pos[1]+2 < 0 || pos[1]+2>7 || pos[0]+2 < 0 || pos[0]+2 > 7) && gridData[pos[1] + 2, pos[0]+2].GetType() != typeof(CheckersPiece))
                    {
                        //if its not your piece then add to valid moves
                        if (((CheckersPiece)gridData[pos[1] + 1, pos[0]+1]).Player1 != this.Player1)
                        {
                            //set highlighted and add back into gridData
                            GridSpace space = (GridSpace)gridData[pos[1]+2, pos[0]+2];

                            //check simulation
                            if (!simulateOnly)
                            {
                                space.Highlighted = true;
                                gridData[pos[1] + 2, pos[0] + 2] = space;
                            }


                            //add move to valid move list
                            validMoves.Add(space);

                        }

                    }
                }
            }


            
            

        }

        public void ClearValidMoves()
        {
<<<<<<< HEAD
<<<<<<< HEAD
<<<<<<< HEAD
<<<<<<< HEAD
<<<<<<< HEAD

            //get grid data
            gridData = main.gameController.currentGrid.returnGridData();

            foreach (GridSpace space in validMoves.ToList())
=======
            foreach(GridSpace space in validMoves)
>>>>>>> parent of 3608648 (fix this bs)
=======
            foreach(GridSpace space in validMoves)
>>>>>>> parent of 3608648 (fix this bs)
=======
            foreach(GridSpace space in validMoves)
>>>>>>> parent of 3608648 (fix this bs)
=======
            foreach(GridSpace space in validMoves)
>>>>>>> parent of 3608648 (fix this bs)
=======
            foreach(GridSpace space in validMoves)
>>>>>>> parent of 3608648 (fix this bs)
            {
                //get position of space
                int posX = space.getPosition()[0];
                int posY = space.getPosition()[1];

                //make it not highlighted
                space.Highlighted = false;


                //add the updated space
                gridData[posY, posX] = space;

                //update grid data
                main.gameController.currentGrid.setGridData(gridData);
            }
            //then clear all the moves
            validMoves.Clear();
        }

        public List<GridSpace> GetValidMoves()
        {
            return validMoves;
        }

    }
}
