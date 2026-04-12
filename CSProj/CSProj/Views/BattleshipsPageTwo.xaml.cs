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
    /// Interaction logic for BattleshipsPageTwo.xaml
    /// </summary>
    public partial class BattleshipsPageTwo : Page
    {

        public MainWindow main = (MainWindow)Application.Current.MainWindow;

        public BattleshipsPageTwo()
        {
            InitializeComponent();

            //initialize board
            Gridsss.InitializeBoardAsync(10, 10, 3);



            //start the timer
            BattleshipsGameTimer.InitializeTimer(900,900);

            //set the current grid and timer for gameController
            main.gameController.currentGrid = Gridsss;
            main.gameController.currentTimer = BattleshipsGameTimer;

            //set the Turn Labels
            main.gameController.player1TurnText = Player1TurnTXT;
            main.gameController.player2TurnText = Player2TurnTXT;

            //set the ListView
            main.gameController.BattleshipsMissileListView = MissileListView;

            //add one to the listview
            main.gameController.AddToBattleshipsListView(1);


        }

    }
}
