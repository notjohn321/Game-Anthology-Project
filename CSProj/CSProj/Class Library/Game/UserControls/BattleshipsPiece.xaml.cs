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
    /// Interaction logic for BattleshipsPiece.xaml
    /// </summary>
    public partial class BattleshipsPiece : UserControl
    {
        //in x-y form
        public List<int[]> PiecePositionsLinkedList { get; set; }
        public List<int[]> PiecePositionsLinkedListRotated {  get; set; }

        public bool Highlighted = false;

        //filepaths that lead to which images to use
        public string NormalImage;
        public string HighlightedImage;

        //defines the colour of the piece, used in gridSpace.
        public int whichColour;

        //main
        public MainWindow main;

        public BattleshipsPiece()
        {
            InitializeComponent();

            this.MouseLeftButtonDown += ClickedPiece;

            System.Windows.Application.Current.Dispatcher.Invoke(() => { main = (MainWindow)System.Windows.Application.Current.MainWindow; });
        }

        private void ClickedPiece(object sender, MouseButtonEventArgs e)
        {
            //check if another piece is highlighted
            if(main.gameController.selectedBattleshipsPiece != null)
            {
                //make sure its not the same as this piece
                if(main.gameController.selectedBattleshipsPiece.NormalImage != NormalImage)
                {

                    //de-highlight the previously selected piece
                    main.gameController.selectedBattleshipsPiece.Highlighted = false;

                    //update that icon back to normal
                    main.gameController.selectedBattleshipsPiece.setIcon(main.gameController.selectedBattleshipsPiece.NormalImage);
                }

            }
            

            if (Highlighted)
            {
                setIcon(NormalImage);

                //set to null since no piece is highlighted
                main.gameController.selectedBattleshipsPiece = this;
            }
            else 
            {
                setIcon(HighlightedImage);

                //set this piece as the selected one
                main.gameController.selectedBattleshipsPiece = this;
            }

            Highlighted = !Highlighted;

        }

        public void setIcon(string imagePath)
        {
            string fullPath = System.IO.Path.GetFullPath(imagePath);

            IconImage.Source = new BitmapImage(new Uri(fullPath, UriKind.Absolute));
        }


    }
}
