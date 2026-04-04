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

            //define relativePos int arrays here
            int[] relativePositionOne   = { 0, 0 };
            int[] relativePositionTwo   = { 0, 1 };
            int[] relativePositionThree = { 0, 2 };
            int[] relativePositionFour  = { 0, 3 };
            int[] relativePositionFive  = { 0, 4 };

            //define lists [prevents issues with adding 
            List<int[]> piece1List = new List<int[]>();
            List<int[]> piece2List = new List<int[]>();
            List<int[]> piece3List = new List<int[]>();
            List<int[]> piece4List = new List<int[]>();
            List<int[]> piece5List = new List<int[]>();

            //add positions
            piece1List.Add(relativePositionOne);
            piece1List.Add(relativePositionTwo);

            piece2List.Add(relativePositionOne);
            piece2List.Add(relativePositionTwo);
            piece2List.Add(relativePositionThree);

            piece3List.Add(relativePositionOne);
            piece3List.Add(relativePositionTwo);
            piece3List.Add(relativePositionThree);

            piece4List.Add(relativePositionOne);
            piece4List.Add(relativePositionTwo);
            piece4List.Add(relativePositionThree);
            piece4List.Add(relativePositionFour);

            piece5List.Add(relativePositionOne);
            piece5List.Add(relativePositionTwo);
            piece5List.Add(relativePositionThree);
            piece5List.Add(relativePositionFour);
            piece5List.Add(relativePositionFive);

            //------------------------------------DEFINING PIECES STARTS HERE!!!

            //Piece 1
            //define the images for that piece to use 
            PieceOne.NormalImage = "Images/Battleships/Large/BattleshipsPiece1.png";
            PieceOne.HighlightedImage = "Images/Battleships/Large/BattleshipsPiece1Highlighted.png";
            
            //set the pieces Icon.
            PieceOne.setIcon("Images/Battleships/Large/BattleshipsPiece1.png");

            //set colour for code
            PieceOne.whichColour = 1;

            //add the relative position int array
            PieceOne.PiecePositionsLinkedList = piece1List;

            //Piece 2
            PieceTwo.NormalImage = "Images/Battleships/Large/BattleshipsPiece2.png";
            PieceTwo.HighlightedImage = "Images/Battleships/Large/BattleshipsPiece2Highlighted.png";
            PieceTwo.setIcon("Images/Battleships/Large/BattleshipsPiece2.png");
            PieceTwo.whichColour = 2;

            PieceTwo.PiecePositionsLinkedList = piece2List;
            
            //Piece 3
            PieceThree.NormalImage = "Images/Battleships/Large/BattleshipsPiece3.png";
            PieceThree.HighlightedImage = "Images/Battleships/Large/BattleshipsPiece3Highlighted.png";
            PieceThree.setIcon("Images/Battleships/Large/BattleshipsPiece3.png");
            PieceThree.whichColour = 3;

            PieceThree.PiecePositionsLinkedList = piece3List;
            //Piece 4
            PieceFour.NormalImage = "Images/Battleships/Large/BattleshipsPiece4.png";
            PieceFour.HighlightedImage = "Images/Battleships/Large/BattleshipsPiece4Highlighted.png";
            PieceFour.setIcon("Images/Battleships/Large/BattleshipsPiece4.png");
            PieceFour.whichColour = 4;

            PieceFour.PiecePositionsLinkedList = piece4List;

            //Piece 5
            PieceFive.NormalImage = "Images/Battleships/Large/BattleshipsPiece5.png";
            PieceFive.HighlightedImage = "Images/Battleships/Large/BattleshipsPiece5Highlighted.png";
            PieceFive.setIcon("Images/Battleships/Large/BattleshipsPiece5.png");
            PieceFive.whichColour = 5;

            PieceFive.PiecePositionsLinkedList = piece5List;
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

                    //show all the pieces again
                    PieceOne.Visibility = Visibility.Visible;
                    PieceTwo.Visibility = Visibility.Visible;
                    PieceThree.Visibility = Visibility.Visible;
                    PieceFour.Visibility = Visibility.Visible;
                    PieceFive.Visibility = Visibility.Visible;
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
