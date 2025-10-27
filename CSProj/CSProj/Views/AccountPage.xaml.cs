using CSProj.Class_Library.Accounts;
using CSProj.Class_Library.Accounts.Statistics;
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
    /// Interaction logic for AccountPage.xaml
    /// </summary>
    public partial class AccountPage : Page
    {
        //command classes
        JSONCommands JSONCommands = new JSONCommands();
        public AccountCommands accountCommands = new AccountCommands();

        //current main window which is open
        public MainWindow main = (MainWindow)Application.Current.MainWindow;


        //player's statistics
        public PlayerStats playerStats = new PlayerStats();
        public PlayerAccount playerAccount = new PlayerAccount();


        


        public AccountPage()
        {
            InitializeComponent();

            //initialize the player account.
            playerAccount = main._PlayerAccount;

            //initialize the current players stats
            playerStats = accountCommands.ReturnPlayerStats(ref playerAccount);

            //set the data context to the current player stats
            this.DataContext = playerStats;

            if (main.GuestAccountActive)
            {
                editBTN.Visibility = Visibility.Hidden;
                swapBTN.Visibility = Visibility.Hidden;
                deleteBTN.Visibility = Visibility.Hidden;
                clearBTN.Visibility = Visibility.Hidden;
            }
            else
            {
                editBTN.Visibility = Visibility.Visible;
                swapBTN.Visibility = Visibility.Visible;
                deleteBTN.Visibility = Visibility.Visible;
                clearBTN.Visibility = Visibility.Visible;
            }

        }


        //Clear Data Button Function
        private void ClearDataBTN(object sender, RoutedEventArgs e)
        {
            //sets the button pressed to Clear
            main.accountButtonPressed = 0;

            PasswordPopUp passwordPopUp = new PasswordPopUp();

            passwordPopUp.ShowDialog();

        }

        //Delete Data Button Function
        private void DeleteDataBTN(object sender, RoutedEventArgs e)
        {
            //sets the button pressed to Delete
            main.accountButtonPressed = 1;

            PasswordPopUp passwordPopUp = new PasswordPopUp();

            passwordPopUp.ShowDialog();
        }

        //Edit Data Button Function
        private void EditDataBTN(object sender, RoutedEventArgs e)
        {
            //sets the button pressed to Edit
            main.accountButtonPressed = 2;

            PasswordPopUp passwordPopUp = new PasswordPopUp();

            passwordPopUp.ShowDialog();
        }


        //LogOut Button Function
        private void LogOutClick(object sender, RoutedEventArgs e)
        {
            //need to do this to access the correct variables.
            main.LogOut();
        }


    }
}
