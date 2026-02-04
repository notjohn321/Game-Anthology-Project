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
    /// Interaction logic for CheckersPage.xaml
    /// </summary>
    public partial class CheckersPage : Page
    {

        public MainWindow main = (MainWindow)Application.Current.MainWindow;


        public CheckersPage()
        {
            InitializeComponent();

            //initialize board
            Gridsss.InitializeBoardAsync(8, 8, 0);

            //start the timer
            CheckersGameTimer.InitializeTimer(300,300);

            //set the current grid and timer for gameController
            main.gameController.currentGrid = Gridsss;
            main.gameController.currentTimer = CheckersGameTimer;

            //set the listviews in gameController
            main.gameController.player1ListView = Player1ListView;
            main.gameController.player2ListView = Player2ListView;

            //set the Turn Labels
            main.gameController.player1TurnText = Player1TurnTXT;
            main.gameController.player2TurnText = Player2TurnTXT;


            
        }

    }
}
