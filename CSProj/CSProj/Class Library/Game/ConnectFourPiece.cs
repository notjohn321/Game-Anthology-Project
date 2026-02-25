using CSProj.Class_Library.Game.UserControls;
using Microsoft.Xaml.Behaviors.Layout;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace CSProj.Class_Library.Game
{
    public partial class ConnectFourPiece : GamePiece
    {
        //attributes and constructors 

        public bool Player1 { get; set; }
        public bool Selected { get; set; } = false;

        //main
        private MainWindow main = (MainWindow)Application.Current.MainWindow;

        public ConnectFourPiece(string path, bool _Player1, bool _Highlighted)
        {
            InitializeComponent();
            setIcon(path);
            Player1 = _Player1;
            Highlighted = _Highlighted;
        }
    }
}
