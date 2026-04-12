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
            int[] relativePositionThree = { 0, -1 };
            int[] relativePositionFour  = { 0, 2 };
            int[] relativePositionFive  = { 0, -2 };

            int[] relativePositionOneRotated   = { 0, 0 };
            int[] relativePositionTwoRotated   = { 1, 0 };
            int[] relativePositionThreeRotated = { -1, 0 };
            int[] relativePositionFourRotated  = { 2, 0 };
            int[] relativePositionFiveRotated  = { -2, 0 };

            //define lists [prevents issues with adding]
            List<int[]> piece1List = new List<int[]>();
            List<int[]> piece2List = new List<int[]>();
            List<int[]> piece3List = new List<int[]>();
            List<int[]> piece4List = new List<int[]>();
            List<int[]> piece5List = new List<int[]>();

            //rotated lists
            List<int[]> piece1ListRotated = new List<int[]>();
            List<int[]> piece2ListRotated = new List<int[]>();
            List<int[]> piece3ListRotated = new List<int[]>();
            List<int[]> piece4ListRotated = new List<int[]>();
            List<int[]> piece5ListRotated = new List<int[]>();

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

            //rotated

            piece1ListRotated.Add(relativePositionOneRotated);
            piece1ListRotated.Add(relativePositionTwoRotated);
                      
            piece2ListRotated.Add(relativePositionOneRotated);
            piece2ListRotated.Add(relativePositionTwoRotated);
            piece2ListRotated.Add(relativePositionThreeRotated);
                      
            piece3ListRotated.Add(relativePositionOneRotated);
            piece3ListRotated.Add(relativePositionTwoRotated);
            piece3ListRotated.Add(relativePositionThreeRotated);
                      
            piece4ListRotated.Add(relativePositionOneRotated);
            piece4ListRotated.Add(relativePositionTwoRotated);
            piece4ListRotated.Add(relativePositionThreeRotated);
            piece4ListRotated.Add(relativePositionFourRotated);
                      
            piece5ListRotated.Add(relativePositionOneRotated);
            piece5ListRotated.Add(relativePositionTwoRotated);
            piece5ListRotated.Add(relativePositionThreeRotated);
            piece5ListRotated.Add(relativePositionFourRotated);
            piece5ListRotated.Add(relativePositionFiveRotated);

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
            PieceOne.PiecePositionsLinkedListRotated = piece1ListRotated;

            //Piece 2
            PieceTwo.NormalImage = "Images/Battleships/Large/BattleshipsPiece2.png";
            PieceTwo.HighlightedImage = "Images/Battleships/Large/BattleshipsPiece2Highlighted.png";
            PieceTwo.setIcon("Images/Battleships/Large/BattleshipsPiece2.png");
            PieceTwo.whichColour = 2;

            PieceTwo.PiecePositionsLinkedList = piece2List;
            PieceTwo.PiecePositionsLinkedListRotated = piece2ListRotated;
            
            //Piece 3
            PieceThree.NormalImage = "Images/Battleships/Large/BattleshipsPiece3.png";
            PieceThree.HighlightedImage = "Images/Battleships/Large/BattleshipsPiece3Highlighted.png";
            PieceThree.setIcon("Images/Battleships/Large/BattleshipsPiece3.png");
            PieceThree.whichColour = 3;

            PieceThree.PiecePositionsLinkedList = piece3List;
            PieceThree.PiecePositionsLinkedListRotated = piece3ListRotated;
            //Piece 4
            PieceFour.NormalImage = "Images/Battleships/Large/BattleshipsPiece4.png";
            PieceFour.HighlightedImage = "Images/Battleships/Large/BattleshipsPiece4Highlighted.png";
            PieceFour.setIcon("Images/Battleships/Large/BattleshipsPiece4.png");
            PieceFour.whichColour = 4;

            PieceFour.PiecePositionsLinkedList = piece4List;
            PieceFour.PiecePositionsLinkedListRotated = piece4ListRotated;

            //Piece 5
            PieceFive.NormalImage = "Images/Battleships/Large/BattleshipsPiece5.png";
            PieceFive.HighlightedImage = "Images/Battleships/Large/BattleshipsPiece5Highlighted.png";
            PieceFive.setIcon("Images/Battleships/Large/BattleshipsPiece5.png");
            PieceFive.whichColour = 5;

            PieceFive.PiecePositionsLinkedList = piece5List;
            PieceFive.PiecePositionsLinkedListRotated = piece5ListRotated;

            //add all of these to gameController
            List<BattleshipsPiece> pieceListForGameController = new List<BattleshipsPiece> { PieceOne, PieceTwo, PieceThree, PieceFour, PieceFive };
            main.gameController.BattleshipsPiecesToPlace = pieceListForGameController;
        }

        public void Click_ContinueBTN(object sender, RoutedEventArgs e)
        {
            //check if all the pieces have been placed
            if (main.gameController.BattleshipPiecesPlacedOnBoard == 5)
            {
                //check whose turn it is
                if (main.gameController.ReturnIfPlayer1Turn())
                {
                    //save this grid
                    main.gameController.BattleshipsPlayer1PiecePositions = main.gameController.currentGrid.returnGridData();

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
                    //save this grid
                    main.gameController.BattleshipsPlayer2PiecePositions = main.gameController.currentGrid.returnGridData();

                    //send the game onto the next gameplay phase
                    main.gameController.WhichGame = 3;
                    main.navigationServiceEx.Navigate(new Uri("Views/BattleshipsPageTwo.xaml", UriKind.RelativeOrAbsolute));

                    main.gameController.TurnTaken();
                }
            }
            else 
            {
                MessageBox.Show("Place All Ships First!");
            }
        }

        public void Click_RotateBTN(object sender, RoutedEventArgs e)
        {
            //if the button is quicked
            if(main.gameController.BattleshipsRotateClicked)
            {
                RotateButton.Foreground = new SolidColorBrush(Colors.Black);
                main.gameController.BattleshipsRotateClicked = false;
            }
            else
            {
                RotateButton.Foreground = new SolidColorBrush(Colors.Green);
                main.gameController.BattleshipsRotateClicked = true;
            }
            

        }
    }
}
