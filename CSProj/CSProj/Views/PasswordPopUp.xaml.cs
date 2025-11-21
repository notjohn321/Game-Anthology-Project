using CSProj.Class_Library.Accounts;
using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.DirectoryServices;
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
    /// Interaction logic for PasswordPopUp.xaml
    /// </summary>
    public partial class PasswordPopUp : MetroWindow
    {
        //current main window which is open
        public MainWindow main = (MainWindow)Application.Current.MainWindow;
        public AccountCommands accountCommands = new AccountCommands();

        //make blank current account
        public PlayerAccount currentAccount = new PlayerAccount();

        public PasswordPopUp()
        {
            InitializeComponent();

            //set the current account variable to the account in Main [which is the current account]
            currentAccount = main._PlayerAccount;

            switch (main.accountButtonPressed)
            {
                case 0:  //CLEAR BUTTON PRESSED
                    PopupClear.Visibility = Visibility.Visible;
                    PopupDelete.Visibility = Visibility.Hidden;
                    PopupEdit.Visibility = Visibility.Hidden;
                    break;

                case 1:  //DELETE BUTTON PRESSED
                    PopupClear.Visibility = Visibility.Hidden;
                    PopupDelete.Visibility = Visibility.Visible;
                    PopupEdit.Visibility = Visibility.Hidden;
                    break;

                case 2:  //EDIT BUTTON PRESSED
                    PopupClear.Visibility = Visibility.Hidden;
                    PopupDelete.Visibility = Visibility.Hidden;
                    PopupEdit.Visibility = Visibility.Visible;
                    break;
                default:
                    break;
            }
        }

        private void popupClearBTN(object sender, RoutedEventArgs e)
        {
            if (ValidateDetails())
            {
                accountCommands.ClearAccountData(currentAccount);
                this.Close();
            }
            
            
        }

        private void popupDeleteBTN(object sender, RoutedEventArgs e)
        {
            if (ValidateDetails())
            {
                accountCommands.DeleteAccount(currentAccount);
                main.LogOut();
                this.Close();
            }

        }

        private void popupEditBTN(object sender, RoutedEventArgs e)
        {
            if(ValidateDetails())
            {
                ValidationFields.Visibility = Visibility.Hidden;
                EditDetailsFields.Visibility = Visibility.Visible;
            }
        }

        private void editDetailsBTN(object sender, RoutedEventArgs e)
        {
            if (accountCommands.EditDetails(EditUsernameTB.Text,EditPasswordTB.Password, currentAccount))
            {
                this.Close();
            }
        }

        private bool ValidateDetails()
        {
            /*if the current account matches the account returned by the details given by the user,
            *then the details must be correct to the account the user is currently in, and therefore
            *they have validated correctly. */
            if (accountCommands.AccountsMatch(currentAccount, accountCommands.AccountViaDetails(usernameTB.Text, passwordTB.Password)))
            {
                MessageBox.Show("Success");
                return true;
            }
            else
            {
                MessageBox.Show("Error : Details did not match current account.");
                return false;
            }
        }
    }
}
