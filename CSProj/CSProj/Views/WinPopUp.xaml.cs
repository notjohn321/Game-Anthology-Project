using CSProj.Class_Library.Accounts;
using CSProj.Class_Library.Accounts.Statistics;
using CSProj.Class_Library.Game;
using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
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
        public MainWindow Main; 
        private AccountCommands acc = new AccountCommands();
        private Thread thread;

        public WinPopUp(int playerWon, MainWindow main, Thread _thread)
        {
            
            InitializeComponent();
            Owner = null;

            //define Main & thread
            Main = main;

            thread = _thread;

            //define which game was just played
            int GamePlayed = main.gameController.WhichGame;       //0 = checkers, 1 = connect four, 2 = battleships  
            
            LevellingSystem levellingSystem = new LevellingSystem(main);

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
            int currentTime = main.gameController.currentTimer.getCurrentTime();
            TimeText.Text = main.gameController.currentTimer.ConvertToTimeFormat(currentTime);


            //------------------ VARIABLES COMMON TO ALL GAMES ----------------
                        //get player's accounts, stats, and if the game is vsAI
            PlayerAccount player1 = main.gameController.player1Account;
            PlayerAccount player2 = main.gameController.player2Account;
            bool vsAI = main.gameController.EloSystem.getVsAI();

            PlayerStats player1Stats = acc.ReturnPlayerStats(ref player1);

            switch (GamePlayed)
            {
                case 0:    //CHECKERS
                    //find the EXP gain from each player
                    int[] expGained_ch = levellingSystem.CalculateEXPGainedCheckers();

                    //-----------------------find the new ELO of each player
                    //first two are player 1, last two are player 2.
                    int[] newElo_ch = main.gameController.EloSystem.CalculateEloOfPlayers(player1Won, main.gameController.versusAI);

                    //find differences
                    int player1Difference_ch = newElo_ch[1] - newElo_ch[0];
                    int player2Difference_ch = newElo_ch[3] - newElo_ch[2];


                    //if vs AI, dont change player 2 text.
                    if (vsAI)
                    {
                        //---------update player 1 account, and update the AI Elo
                        player1Stats.updateStats(newElo_ch[1], currentTime, expGained_ch[0], player1Won, vsAI, 0);

                        //set ELO text
                        if (player1Difference_ch < 0)
                        {
                            Player1ELOText.Text = player1Difference_ch.ToString();
                        }
                        else
                        {
                            Player1ELOText.Text = "+" + player1Difference_ch;
                        }
                        Player2ELOText.Text = "N/A";

                        //set EXP text
                        Player1EXPText.Text = "+" + expGained_ch[0];
                        Player2EXPText.Text = "N/A";
                    }
                    else
                    {
                        //---------update player 1 adn 2 accounts, update normal Elo.
                        //get player 2's stats
                        PlayerStats player2Stats = acc.ReturnPlayerStats(ref player2);

                        //update both accounts
                        player1Stats.updateStats(newElo_ch[1], currentTime, expGained_ch[0], player1Won, vsAI, 0);
                        player2Stats.updateStats(newElo_ch[3], currentTime, expGained_ch[1], !player1Won, vsAI, 0);


                        //set ELO text
                        if (player1Difference_ch < 0)
                        {
                            Player1ELOText.Text = player1Difference_ch.ToString();
                        }
                        else
                        {
                            Player1ELOText.Text = "+" + player1Difference_ch;
                        }

                        if (player2Difference_ch < 0)
                        {
                            Player2ELOText.Text = player2Difference_ch.ToString();
                        }
                        else
                        {
                            Player2ELOText.Text = "+" + player2Difference_ch;
                        }

                        //set EXP text
                        Player1EXPText.Text = "+" + expGained_ch[0];
                        Player2EXPText.Text = "+" + expGained_ch[1];

                        //first make sure accounts aren't swapped. Then set main stats.
                        if (main.gameController.AccountsSwapped)
                        {
                            main._PlayerStats = player2Stats;
                        }
                        else
                        {
                            main._PlayerStats = player1Stats;
                        }
                    }

                    //clear values to prevent errors.
                    main.gameController.EloSystem.ClearValues();
                    main.gameController.EndGame();

                    //------------update the stats in main. [this is in case of an AI game.]
                    if (!main.gameController.AccountsSwapped)
                    {
                        main._PlayerStats = player1Stats;

                    }
                    break;


                case 1:      //CONNECT FOUR

                    //find the EXP gain from each player
                    int[] expGained_c4 = levellingSystem.CalculateEXPGainedConnectFour(player1Won);

                    //-----------------------find the new ELO of each player
                    //first two are player 1, last two are player 2.
                    int[] newElo_c4 = main.gameController.EloSystem.CalculateEloOfPlayers(player1Won, main.gameController.versusAI);

                    //find differences
                    int player1Difference_c4 = newElo_c4[1] - newElo_c4[0];
                    int player2Difference_c4 = newElo_c4[3] - newElo_c4[2];


                    //if vs AI, dont change player 2 text.
                    if (vsAI)
                    {
                        //---------update player 1 account, and update the AI Elo
                        player1Stats.updateStats(newElo_c4[1], currentTime, expGained_c4[0], player1Won, vsAI, 1);

                        //set ELO text
                        if (player1Difference_c4 < 0)
                        {
                            Player1ELOText.Text = player1Difference_c4.ToString();
                        }
                        else
                        {
                            Player1ELOText.Text = "+" + player1Difference_c4;
                        }
                        Player2ELOText.Text = "N/A";

                        //set EXP text
                        Player1EXPText.Text = "+" + expGained_c4[0];
                        Player2EXPText.Text = "N/A";
                    }
                    else
                    {
                        //---------update player 1 and 2 accounts, update normal Elo.
                        //get player 2's stats
                        PlayerStats player2Stats = acc.ReturnPlayerStats(ref player2);

                        //update both accounts
                        player1Stats.updateStats(newElo_c4[1], currentTime, expGained_c4[0], player1Won, vsAI, 1);
                        player2Stats.updateStats(newElo_c4[3], currentTime, expGained_c4[1], !player1Won, vsAI, 1);


                        //set ELO text
                        if (player1Difference_c4 < 0)
                        {
                            Player1ELOText.Text = player1Difference_c4.ToString();
                        }
                        else
                        {
                            Player1ELOText.Text = "+" + player1Difference_c4;
                        }

                        if (player2Difference_c4 < 0)
                        {
                            Player2ELOText.Text = player2Difference_c4.ToString();
                        }
                        else
                        {
                            Player2ELOText.Text = "+" + player2Difference_c4;
                        }

                        //set EXP text
                        Player1EXPText.Text = "+" + expGained_c4[0];
                        Player2EXPText.Text = "+" + expGained_c4[1];

                        //first make sure accounts aren't swapped. Then set main stats.
                        if (main.gameController.AccountsSwapped)
                        {
                            main._PlayerStats = player2Stats;
                        }
                        else
                        {
                            main._PlayerStats = player1Stats;
                        }
                    }

                    //clear values to prevent errors.
                    main.gameController.EloSystem.ClearValues();
                    main.gameController.EndGame();

                    //------------update the stats in main. [this is in case of an AI game.]
                    if (!main.gameController.AccountsSwapped)
                    {
                        main._PlayerStats = player1Stats;

                    }
                    break;

                case 2: //BATTLESHIPS
                    //find the EXP gain from each player
                    
                    //int[] expGained_bs = levellingSystem.CalculateEXPGainedBattleships(player1Won);

                    //-----------------------find the new ELO of each player
                    //first two are player 1, last two are player 2.
                    //int[] newElo_bs = main.gameController.EloSystem.CalculateEloOfPlayers(player1Won, main.gameController.versusAI);

                    //find differences
                    //int player1Difference_bs = newElo_bs[1] - newElo_bs[0];
                    //int player2Difference_bs = newElo_bs[3] - newElo_bs[2];


                    //if vs AI, dont change player 2 text.
                    if (vsAI)
                    {
                        //---------update player 1 account, and update the AI Elo
                        //player1Stats.updateStats(newElo_bs[1], currentTime, expGained_bs[0], player1Won, vsAI, 2);

                        //set ELO text
                        //if (player1Difference_bs < 0)
                        //{
                        //    Player1ELOText.Text = player1Difference_bs.ToString();
                        //}
                        //else
                        //{
                        //    Player1ELOText.Text = "+" + player1Difference_bs;
                        //}
                        //Player2ELOText.Text = "N/A";
                        //
                        ////set EXP text
                        //Player1EXPText.Text = "+" + expGained_bs[0];
                        //Player2EXPText.Text = "N/A";
                    }
                    else
                    {
                        //---------update player 1 and 2 accounts, update normal Elo.
                        //get player 2's stats
                        //PlayerStats player2Stats = acc.ReturnPlayerStats(ref player2);
                        //
                        ////update both accounts
                        //player1Stats.updateStats(newElo_bs[1], currentTime, expGained_bs[0], player1Won, vsAI, 2);
                        //player2Stats.updateStats(newElo_bs[3], currentTime, expGained_bs[1], !player1Won, vsAI, 2);
                        //
                        //
                        ////set ELO text
                        //if (player1Difference_c4 < 0)
                        //{
                        //    Player1ELOText.Text = player1Difference_bs.ToString();
                        //}
                        //else
                        //{
                        //    Player1ELOText.Text = "+" + player1Difference_bs;
                        //}
                        //
                        //if (player2Difference_c4 < 0)
                        //{
                        //    Player2ELOText.Text = player2Difference_bs.ToString();
                        //}
                        //else
                        //{
                        //    Player2ELOText.Text = "+" + player2Difference_bs;
                        //}
                        //
                        ////set EXP text
                        //Player1EXPText.Text = "+" + expGained_bs[0];
                        //Player2EXPText.Text = "+" + expGained_bs[1];
                        //
                        ////first make sure accounts aren't swapped. Then set main stats.
                        //if (main.gameController.AccountsSwapped)
                        //{
                        //    main._PlayerStats = player2Stats;
                        //}
                        //else
                        //{
                        //    main._PlayerStats = player1Stats;
                        //}
                    }

                    //clear values to prevent errors.
                    //main.gameController.EloSystem.ClearValues();
                    //main.gameController.EndGame();
                    //
                    ////------------update the stats in main. [this is in case of an AI game.]
                    //if (!main.gameController.AccountsSwapped)
                    //{
                    //    main._PlayerStats = player1Stats;
                    //
                    //}
                    break;

                default:
                    break;
            }
            

            this.ShowDialog();


        }

        public void BackHomeBTN(object sender, RoutedEventArgs e)
        {

            //clear the values in gameController
            Main.gameController.EndGame();

            //send the user back to the menu page there
            Main.Dispatcher.BeginInvoke(() => { Main.navigationServiceEx.Navigate(new Uri("Views/BlankPage.xaml", UriKind.RelativeOrAbsolute)); });

            this.Close();
        }
    }
}
