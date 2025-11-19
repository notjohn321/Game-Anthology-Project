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

        public CheckersPiece()
        {
            InitializeComponent();
        }

        //methods
        public override void ClickedPiece(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show("Clicked Checker Piece!!!!!");
        }

        public CheckersPiece[] FindValidMoves()
        {
            return new CheckersPiece[] { };
        }

    }
}
