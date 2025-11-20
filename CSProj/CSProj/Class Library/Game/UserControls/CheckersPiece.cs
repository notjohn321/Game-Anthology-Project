using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;

namespace CSProj.Class_Library.Game.UserControls
{
    public partial class CheckersPiece : GamePiece
    {

        //attributes and constructor
        public bool Highlighted { get; set; }
        public bool Player1 { get; set; }

        //movement logic
        public GameGrid currentGrid { get; set; }
        private object[,] gridData { get; set; }
        
        private List<GridSpace> validMoves = new List<GridSpace>();
        
        
        public CheckersPiece(string path, bool _Player1,bool _Highlighted)
        {
            InitializeComponent();
            setIcon(path);
            Player1 = _Player1;
            Highlighted = _Highlighted;
        }

        //methods
        //Will show the highlighted spots depending on what moves are valid 
        public override void ClickedPiece(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show("Clicked Checker Piece!!!!!");
            FindValidMoves(0,getPosition());
            foreach(GridSpace space in validMoves)
            {
                int[] spacePos = new int[2];
                spacePos = space.getPosition();
                MessageBox.Show(spacePos[0].ToString() + " " + spacePos[1].ToString());
            }
        }

        //finds the valid grid spaces
        public void FindValidMoves(int depth, int[] pos)
        {

            //get current grid data
            gridData = currentGrid.returnGridData();

            //is Top Left occupied? [if statement runs if No]
            if (gridData[pos[1]-1, pos[0]-1].GetType() != typeof(CheckersPiece))
            {
                if(depth == 0)
                {
                    validMoves.Add((GridSpace)gridData[pos[1]-1, pos[0]-1]);
                }
            }
            //is Top Left of that occupied? [if statement runs if No]
            else if (gridData[pos[1] - 2, pos[0]-2].GetType() != typeof(CheckersPiece))
            {
                validMoves.Add((GridSpace)gridData[pos[1]-2, pos[0]-2]);
                depth+=1;
                //start again from the last position checked
                FindValidMoves(depth, new int[2] { pos[0]-2, pos[1]-2 });
            }

            //is Top Right occupied?
            if (gridData[pos[1]-1, pos[0]+1].GetType() != typeof(CheckersPiece))
            {
                if (depth==0)
                {
                    validMoves.Add((GridSpace)gridData[pos[1]-1, pos[0]+1]);
                }
            }
            //is Top Right of that occupied?
            else if(gridData[pos[1]-2, pos[0]+2].GetType() != typeof(CheckersPiece))
            {
                validMoves.Add((GridSpace)gridData[pos[1]-2, pos[0]+2]);
                depth+=1;
                //start again from the last position checked
                FindValidMoves(depth, new int[2] { pos[0]+2, pos[1]-2 });
            }

        }

    }
}
