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

namespace CSProj.Views
{
    /// <summary>
    /// Interaction logic for ConnectFourPage.xaml
    /// </summary>
    public partial class ConnectFourPage : Page
    {
        public MainWindow main = (MainWindow)Application.Current.MainWindow;

        public ConnectFourPage()
        {
            InitializeComponent();

            //initialize board
            Gridsss.InitializeBoardAsync(7, 6, 1);

            //start the timer
            ConnectFourGameTimer.InitializeTimer(480, 480);

            //set the current grid and timer for gameController
            main.gameController.currentGrid = Gridsss;
            main.gameController.currentTimer = ConnectFourGameTimer;

            //set the listviews in gameController
            main.gameController.player1ListView = Player1ListView;
            main.gameController.player2ListView = Player2ListView;

            //set the Turn Labels
            main.gameController.player1TurnText = Player1TurnTXT;
            main.gameController.player2TurnText = Player2TurnTXT;
        }
    }
}
