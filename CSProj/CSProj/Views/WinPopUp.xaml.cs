using CSProj.Class_Library.Game;
using MahApps.Metro.Controls;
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
    /// Interaction logic for WinPopUp.xaml
    /// </summary>
    public partial class WinPopUp : MetroWindow
    {
        public MainWindow main = (MainWindow)Application.Current.MainWindow;
        private LevellingSystem levellingSystem = new LevellingSystem();

        public WinPopUp(int playerWon)
        {
            InitializeComponent();

            //alters text depending on who won
            if(playerWon == 1)
            {
                Player1WinText.Visibility = Visibility.Visible;
                Player2WinText.Visibility = Visibility.Hidden;
            }
            else
            {
                Player1WinText.Visibility = Visibility.Hidden;
                Player2WinText.Visibility = Visibility.Visible;
            }

            //convert to time, and use the current time to convert it.
            TimeText.Text = main.gameController.currentTimer.ConvertToTimeFormat(main.gameController.currentTimer.getCurrentTime());

            //find the EXP gain from each player
            int[] expGained  = levellingSystem.CalculateEXPGainedCheckers();

            //set the text correctly
            Player1EXPText.Text = "+" + expGained[0];
            Player2EXPText.Text = "+" + expGained[1];
            
        }

        public void BackHomeBTN(object sender, RoutedEventArgs e)
        {
            //clear the values in gameController
            main.gameController.EndGame();

            //send the user back to the menu page there
            main.navigationServiceEx.Navigate(new Uri("Views/CheckersMenuPage.xaml", UriKind.RelativeOrAbsolute));

            //update the player's statistics and save that.
            //TODO WHEN STATISTICS + ELO DONE!!!

            this.Close();
        }
    }
}
