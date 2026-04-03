using CSProj.Class_Library.Game.UserControls;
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
using System.Windows.Shapes;

namespace CSProj.Views
{
    /// <summary>
    /// Interaction logic for BattleshipsPageOne.xaml
    /// </summary>
    public partial class BattleshipsPageOne : Page
    {

        public MainWindow main = (MainWindow)Application.Current.MainWindow;

        public BattleshipsPageOne()
        {
            InitializeComponent();

            //initialize board
            Gridsss.InitializeBoardAsync(10, 10, 2);

            //set the current grid and timer for gameController
            main.gameController.currentGrid = Gridsss;

            //set the Turn Labels
            main.gameController.player1TurnText = Player1TurnTXT;
            main.gameController.player2TurnText = Player2TurnTXT;


            //define the images for that piece to use 
            PieceOne.NormalImage = "Images/Battleships/Large/BattleshipsPiece1.png";
            PieceOne.HighlightedImage = "Images/Battleships/Large/BattleshipsPiece1Highlighted.png";
            
            //set the pieces Icon.
            PieceOne.setIcon("Images/Battleships/Large/BattleshipsPiece1.png");


            //define the images for that piece to use 
            PieceTwo.NormalImage = "Images/Battleships/Large/BattleshipsPiece2.png";
            PieceTwo.HighlightedImage = "Images/Battleships/Large/BattleshipsPiece2Highlighted.png";

            //set the pieces Icon.
            PieceTwo.setIcon("Images/Battleships/Large/BattleshipsPiece2.png");


        }

        public void Click_ContinueBTN(object sender, RoutedEventArgs e)
        {
            //check if all the pieces have been placed
            if (main.gameController.BattleshipPiecesPlacedOnBoard == 5)
            {
                //check whose turn it is
                if (main.gameController.ReturnIfPlayer1Turn())
                {
                    //reset the page and show the Player 2 screen
                    Gridsss.InitializeBoardAsync(10, 10, 2);
                    main.gameController.BattleshipPiecesPlacedOnBoard = 0;
                    
                    main.gameController.TurnTaken();
                }
                else
                {
                    //send the game onto the next gameplay phase
                    main.gameController.WhichGame = 3;
                    main.navigationServiceEx.Navigate(new Uri("Views/BattleshipsPageTwo.xaml", UriKind.RelativeOrAbsolute));
                }
            }
        }
    }
}
