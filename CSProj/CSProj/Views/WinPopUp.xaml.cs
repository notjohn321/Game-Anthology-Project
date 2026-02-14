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

            bool player1Won;
            //alters text depending on who won
            if(playerWon == 1)
            {
                Player1WinText.Visibility = Visibility.Visible;
                Player2WinText.Visibility = Visibility.Hidden;
                player1Won = true;
            }
            else
            {
                Player1WinText.Visibility = Visibility.Hidden;
                Player2WinText.Visibility = Visibility.Visible;
                player1Won = false;
            }

            //convert to time, and use the current time to convert it.
            TimeText.Text = main.gameController.currentTimer.ConvertToTimeFormat(main.gameController.currentTimer.getCurrentTime());

            //find the EXP gain from each player
            int[] expGained  = levellingSystem.CalculateEXPGainedCheckers();

            //------find the new ELO of each player
            //first two are player 1, last two are player 2.
            int[] newElo = main.gameController.EloSystem.CalculateEloOfPlayers(player1Won, main.gameController.versusAI);

            //find differences
            int player1Difference = newElo[1] - newElo[0];
            int player2Difference = newElo[3] - newElo[2];




            //if vs AI, dont change player 2 text.
            if (main.gameController.EloSystem.getVsAI())
            {
                //set ELO text
                if(player1Difference < 0)
                {
                    Player1ELOText.Text = player1Difference.ToString();
                }
                else
                {
                    Player1ELOText.Text = "+" + player1Difference;
                }
                Player2ELOText.Text = "N/A";

                //set EXP text
                Player1EXPText.Text = "+" + expGained[0];
                Player2EXPText.Text = "N/A";
            }
            else
            {
                //set ELO text
                if (player1Difference < 0)
                {
                    Player1ELOText.Text = player1Difference.ToString();
                }
                else
                {
                    Player1ELOText.Text = "+" + player1Difference;
                }

                if (player2Difference < 0)
                {
                    Player2ELOText.Text = player2Difference.ToString();
                }
                else
                {
                    Player2ELOText.Text = "+" + player2Difference;
                }

                //set EXP text
                Player1EXPText.Text = "+" + expGained[0];
                Player2EXPText.Text = "+" + expGained[1];
            }
            
            //clear values to prevent errors.
            main.gameController.EloSystem.ClearValues();
            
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
