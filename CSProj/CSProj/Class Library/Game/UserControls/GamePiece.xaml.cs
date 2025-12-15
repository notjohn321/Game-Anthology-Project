using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CSProj.Class_Library.Game.UserControls
{
    /// <summary>
    /// Interaction logic for GamePiece.xaml
    /// </summary>
    public partial class GamePiece : UserControl
    {
        // attributes
        // image/icon handled in GamePiece.xaml

        //POSITION IS SET IN x-y COORDINATES
        private int[] Position { get; set; }

        public bool PreviousMove { get; set; }
        public bool Highlighted { get; set; }

        //constructors and get / set commands
        public GamePiece() 
        {
            InitializeComponent();
            this.MouseLeftButtonDown += ClickedPiece;
        }

        //on click method
        public virtual void ClickedPiece(object sender, MouseButtonEventArgs e) 
        {
            MessageBox.Show("Clicked ! ! ! !");
        }

        public int[] getPosition()
        {
            return Position;
        }

        public void setPosition(int[] newPos)
        {
            Position = newPos;
        }

        public void setIcon(string imagePath)
        {
            string fullPath = System.IO.Path.GetFullPath(imagePath);

            IconImage.Source = new BitmapImage(new Uri(fullPath, UriKind.Absolute));
        }
    }
}
