using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace CSProj.Class_Library.Game.UserControls
{
    public partial class GridSpace : GamePiece
    {

        //attributes and constructor
        bool Highlighted { get; set; }

        public bool White { get; set; }

        public GameGrid currentGrid {  get; set; }

        public GridSpace(string path, bool _White, bool _Highlighted)
        {
            InitializeComponent();
            setIcon(path);
            White = _White;
            Highlighted = _Highlighted;
        }


        //methods

        public override void ClickedPiece(object sender, MouseButtonEventArgs e)
        {
            MessageBox.Show("Clicked Grid Space!!!!!");
        }

        public void RemovePieces()
        {

        }

        public void MovePiece()
        {

        }

    }
}
