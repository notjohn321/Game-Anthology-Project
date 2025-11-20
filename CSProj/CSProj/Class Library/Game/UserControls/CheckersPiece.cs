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
            List<GridSpace> validMoves = FindValidMoves(0);
        }

        //finds the valid grid spaces
        public List<GridSpace> FindValidMoves(int depth)
        {

            return new List<GridSpace> { };
        }

    }
}
