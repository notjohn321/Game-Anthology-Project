using System.Windows;
using System.Linq;
using System.Windows.Navigation;
using MahApps.Metro.Controls;
using MenuItem = CSProj.ViewModels.MenuItem;
using CSProj.Class_Library.Accounts;
using System.Net;
using System.Security.Principal;
using CSProj.Class_Library.Accounts.Statistics;
using CSProj.Views;
using System.Windows.Input;

namespace CSProj
{
    public partial class MainWindow : MetroWindow
    {
        public readonly Navigation.NavigationServiceEx navigationServiceEx;

        public bool LoggedIn = false;
        public bool CreatedAccount = false;
        public bool GuestAccountActive = false;

        //this will be passed to the pop up to determine which button to show
        //0 = Clear
        //1 = Delete
        //2 = Edit
        public int accountButtonPressed = 0;

        public AccountCommands AccountCommands = new AccountCommands();
        JSONCommands JSONCommands = new JSONCommands();

        public PlayerAccount _PlayerAccount = new PlayerAccount();
        public PlayerStats _PlayerStats = new PlayerStats();



        #region windowInit
        public MainWindow()
        {
            InitializeComponent();

            //this is linking the various methods from the UI to the methods that Ive made here
            this.navigationServiceEx = new Navigation.NavigationServiceEx();
            this.navigationServiceEx.Navigated += this.NavigationServiceEx_OnNavigated;
            this.HamburgerMenuControl.Content = this.navigationServiceEx.Frame;

            //loads the first page, in this case, the login page.
            this.Loaded += (sender, args) => this.navigationServiceEx.Navigate(new Uri("Views/CheckersMenuPage.xaml", UriKind.RelativeOrAbsolute));

            //subscribe to the button down event
            this.KeyDown += MainWindow_KeyDown;


        }

        private void MainWindow_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            //check if a game is currently in progress
            if (!gameController.isGameInProgress())
            {
                return;
            }

            if (e.Key == Key.P)
            {
                PausePopUp PauseScreen = new PausePopUp();

                gameController.currentTimer.StopTimer();

                PauseScreen.ShowDialog();
            }
        }

        //This runs whenever we press a button on the hamburger menu
        private void HamburgerMenuControl_OnItemInvoked(object sender, HamburgerMenuItemInvokedEventArgs e)
        {
            //if the option we choose is a menu item that navigates to another page...
            if (e.InvokedItem is MenuItem menuItem && menuItem.IsNavigation)
            {
                //then it will set the content of the main view to the page linked to the menu item we clicked.
                this.navigationServiceEx.Navigate(menuItem.NavigationDestination);
            }
        }

        //upon navigating to a new page, then we change the current page of the main view to the one that we've navigated to 
        private void NavigationServiceEx_OnNavigated(object sender, NavigationEventArgs e)
        {
            //This makes the UI highlight the current menu item that we're on.
            this.HamburgerMenuControl.SetCurrentValue(HamburgerMenu.SelectedItemProperty,
                this.HamburgerMenuControl.Items
                    .OfType<MenuItem>()
                    .FirstOrDefault(x => x.NavigationDestination == e.Uri));
            this.HamburgerMenuControl.SetCurrentValue(HamburgerMenu.SelectedOptionsItemProperty,
                this.HamburgerMenuControl
                    .OptionsItems
                    .OfType<MenuItem>()
                    .FirstOrDefault(x => x.NavigationDestination == e.Uri));

            

        }

        #endregion

        #region logging in & out



        //hides login grid and shows account grid
        private void GoToAccountPage(object sender, RoutedEventArgs e) 
        {
            AccountCreateGrid.Visibility= Visibility.Visible;
            LoginScreenGrid.Visibility= Visibility.Hidden;

            //clears input when swapping pages.
            UsernameTB.Text = string.Empty;
            PasswordTB.Password = string.Empty;
        }

        //hides account grid and shows login grid
        private void GoToLoginPage(object sender, RoutedEventArgs e)
        {
            AccountCreateGrid.Visibility = Visibility.Hidden;
            LoginScreenGrid.Visibility = Visibility.Visible;

            //clears input when swapping pages.
            CreatedUsernameTB.Text = string.Empty;
            CreatedPasswordTB.Password = string.Empty;
        }

        //login button logic
        private void LogInButton(object sender, RoutedEventArgs e)
        {
            //logged in value from whether it logged in correctly or not.
            LoggedIn = AccountCommands.Login(UsernameTB.Text, PasswordTB.Password, ref _PlayerAccount, ref _PlayerStats);

            if (LoggedIn)
            {
                //clear all input fields
                CreatedUsernameTB.Text = string.Empty;
                CreatedPasswordTB.Password = string.Empty;
                UsernameTB.Text = string.Empty;
                PasswordTB.Password = string.Empty;

                //turns off login grid and instead turns on hamburger grid.
                this.LoginScreenGrid.Visibility = Visibility.Hidden;
                this.Hamburger.Visibility = Visibility.Visible;
            }

        }

        //create account button logic
        private void CreateAccount(object sender, RoutedEventArgs e)
        {
            CreatedAccount = AccountCommands.CreateAccount(CreatedUsernameTB.Text, CreatedPasswordTB.Password);

            if (CreatedAccount)
            {
                //must come before the grids get turned off otherwise the values would be wrong.
                AccountCommands.Login(CreatedUsernameTB.Text, CreatedPasswordTB.Password, ref _PlayerAccount, ref _PlayerStats);

                //clear all input fields
                CreatedUsernameTB.Text = string.Empty;
                CreatedPasswordTB.Password = string.Empty;
                UsernameTB.Text = string.Empty;
                PasswordTB.Password = string.Empty;

                //turns off create account grid and instead turns on hamburger grid.
                this.AccountCreateGrid.Visibility = Visibility.Hidden;
                this.Hamburger.Visibility = Visibility.Visible;

                
                
            }

        
        }

        private void CreateGuestAccount(object sender, RoutedEventArgs e)
        {
            //set account to guest account
            _PlayerAccount = new PlayerAccount(-2, "Guest", "Guest");
            GuestAccountActive = true;

            this.AccountCreateGrid.Visibility = Visibility.Hidden;
            this.Hamburger.Visibility = Visibility.Visible;
        }

        public void LogOut()
        {
            List<PlayerStats> savedStats = new List<PlayerStats>();

            //ID -2 is a guest, so if a guest, just log it out w/out saving data.
            if(_PlayerAccount.getID() == -2)
            {
                //ensure guest account not active by changing boolean
                GuestAccountActive = false;

            }
            else //if not a guest
            {
                //get the stats list
                savedStats = JSONCommands.DeSerializePlayerStats();

                //find index of matching playerstat class to the playeraccount class
                for(int i = 0; i < savedStats.Count; i++)
                {
                    if(savedStats[i].ID == _PlayerAccount.getID())
                    {
                        //set the saved stat in the list to the most up to date player statistics
                        savedStats[i] = _PlayerStats;
                    }
                }

                //then serialize that list
                JSONCommands.SerializePlayerStats(savedStats);

                //ensure player not logged in by changing boolean
                LoggedIn = false;

            }

            //go back to login screen
            this.Hamburger.Visibility = Visibility.Hidden;
            this.LoginScreenGrid.Visibility = Visibility.Visible;

            //set current account to empty
            _PlayerAccount = new PlayerAccount(0, "null", "null");

            navigationServiceEx.Navigate(new Uri("Views/CheckersMenuPage.xaml", UriKind.RelativeOrAbsolute));

        }

        #endregion



    }
}