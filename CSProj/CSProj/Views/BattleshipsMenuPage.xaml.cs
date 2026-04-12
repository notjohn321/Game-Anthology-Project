using CSProj.Class_Library.Accounts;
using CSProj.Class_Library.Game;
using CSProj.Class_Library.Game.UserControls;
using CSProj.Navigation;
using CSProj.ViewModels;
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
    /// Interaction logic for BattleshipsMenuPage.xaml
    /// </summary>
    public partial class BattleshipsMenuPage : Page
    {
        public MainWindow main = (MainWindow)Application.Current.MainWindow;
        public AccountCommands accountCommands = new AccountCommands();
        private LevellingSystem levellingSystem = new LevellingSystem((MainWindow)Application.Current.MainWindow);

        public BattleshipsMenuPage()
        {
            InitializeComponent();

            //set the text in the UI
            
            //make sure it's not a guest account
            if (!main.GuestAccountActive)
            {
                LevelText.Content = levellingSystem.ConvertToLevel((int)main._PlayerStats.EXPs[0])[0];

                LocalEloText.Content = main._PlayerStats.ELO[0];

                AIEloText.Content = main._PlayerStats.ELO[1];

                EloBasedBTN.Visibility = Visibility.Visible;
                EloBasedLabel.Visibility = Visibility.Visible;
            }
            else
            {
                LevelText.Content = "1";

                LocalEloText.Content = "200";

                AIEloText.Content = "200";

                EloBasedBTN.Visibility = Visibility.Hidden;
                EloBasedLabel.Visibility = Visibility.Hidden;
            }
                

        }

        //Open Local Player Grid to sign in
        public void PlayLocalBTN(object sender, RoutedEventArgs e)
        {
            AIPlayGrid.Visibility = Visibility.Hidden;
            LocalPlayGrid.Visibility = Visibility.Visible;

        }

        //----------------- AI PLAY BUTTONS -------------------

        public void PlayAIBTN(object sender, RoutedEventArgs e)
        {
            AIPlayGrid.Visibility = Visibility.Visible;
            LocalPlayGrid.Visibility = Visibility.Hidden;
        }

        public void PlayAIEasyBTN(object sender, RoutedEventArgs e)
        {
            //sets elo to 220 and finds difficulty
            main.gameController.BattleshipsOpp.setELO(220);
            main.gameController.BattleshipsOpp.findDifficulty();

            PlayAI();
        }

        public void PlayAIMediumBTN(object sender, RoutedEventArgs e)
        {
            //sets elo to 375 and finds difficulty
            main.gameController.BattleshipsOpp.setELO(375);
            main.gameController.BattleshipsOpp.findDifficulty();

            PlayAI();
        }

        public void PlayAIHardBTN(object sender, RoutedEventArgs e)
        {
            //sets elo to 600 and finds difficulty
            main.gameController.BattleshipsOpp.setELO(600);
            main.gameController.BattleshipsOpp.findDifficulty();

            PlayAI();
        }

        public void PlayAIDifficultyBTN(object sender, RoutedEventArgs e)
        {
            //sets elo to the value of the difficulty slider and finds difficulty
            main.gameController.BattleshipsOpp.setELO((int)DifficultySlider.Value);
            main.gameController.BattleshipsOpp.findDifficulty();

            PlayAI();

        }

        public void PlayAIEloBTN(object sender, RoutedEventArgs e)
        {
            //sets elo to the players ELO and finds difficulty    
            main.gameController.BattleshipsOpp.setELO((int)main._PlayerStats.ELO[1]);
            main.gameController.setGameInProgress(false);
            main.gameController.BattleshipsOpp.findDifficulty();
            PlayAI();
        }

        public void PlayAI()
        {
            //set player account
            main.gameController.player1Account = main._PlayerAccount;

            //AI
            main.gameController.EloSystem.setVsAI(true);
            main.gameController.versusAI = true;
            
            //game management
            main.gameController.setGameInProgress(true);
            main.gameController.WhichGame = 2;
            main.navigationServiceEx.Navigate(new Uri("Views/BattleshipsPageOne.xaml", UriKind.RelativeOrAbsolute));
        }

        //--------------- LOCAL PLAY BUTTONS ------------------------
        //submitted account details and pressed send
        public void PlayWithAccount(object sender, RoutedEventArgs e)
        {
            //find account via details
            string username = usernameTB.Text;
            string password = passwordTB.Password;

            PlayerAccount player2Account = new PlayerAccount();
            player2Account = accountCommands.AccountViaDetails(username, password);


            //if there is a null error, the details are wrong, so popup saying something's wrong
            if(player2Account.ID == -1)
            {
                MessageBox.Show("Details Do Not Match Any Accounts");
                return;
            }
            else
            {
                //set account details in gameController
                //if player 1 = white...
                if (PlayerOneWhiteBool.IsChecked == true)
                {
                    main.gameController.player1Account = main._PlayerAccount;
                    main.gameController.player2Account = player2Account;
                    main.gameController.AccountsSwapped = false;
                }
                else
                {
                    main.gameController.player2Account = main._PlayerAccount;
                    main.gameController.player1Account = player2Account;
                    main.gameController.AccountsSwapped = true;
                }


                //if the two accounts are the same, then that must be stopped to prevent glitching.
                if (accountCommands.AccountsMatch(main.gameController.player1Account, main.gameController.player2Account))
                {
                    MessageBox.Show("Both Accounts Are The Same.");
                    main.gameController.player1Account = null;
                    main.gameController.player2Account = null;
                    return;
                }


                //start the game and change pages
                main.gameController.versusAI = false;
                main.gameController.setGameInProgress(true);
                main.gameController.WhichGame = 2;
                main.navigationServiceEx.Navigate(new Uri("Views/BattleshipsPageOne.xaml", UriKind.RelativeOrAbsolute));
            }


        }

        public void PlayWithGuest(object sender, RoutedEventArgs e)
        {
            //set player 2 as guest, and find the player 1 account
            PlayerAccount player2Account = new PlayerAccount(-2, "Guest", "Guest");
            PlayerAccount player1Account = main._PlayerAccount;

            //set account details in gameController
            //if player 1 = white...
            if (PlayerOneWhiteBool.IsChecked == true)
            {
                main.gameController.player1Account = player1Account;
                main.gameController.player2Account = player2Account;
            }
            else
            {
                main.gameController.player2Account = player1Account;
                main.gameController.player1Account = player2Account;
            }

            //start the game and change pages
            main.gameController.versusAI = false;
            main.gameController.setGameInProgress(true);
            main.gameController.WhichGame = 2;
            main.navigationServiceEx.Navigate(new Uri("Views/BattleshipsPageOne.xaml", UriKind.RelativeOrAbsolute));
        }


    }
}
