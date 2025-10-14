using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;

namespace CSProj.Class_Library.Accounts
{
    public class AccountCommands
    {
        JSONCommands JSONCommands = new JSONCommands();

        //Login Stuff
        public PlayerAccount AccountViaDetails(string Username, string Password)
        {
            //init a new player list
            List<PlayerAccount> PlayerList = new List<PlayerAccount>();

            //get the playeraccounts from the JSON file
            PlayerList = JSONCommands.DeSerializePlayerAccounts();

            //This means that if an account isnt found then it returns the null error account.
            PlayerAccount OutputAccount = new PlayerAccount(-1, "null error", "");
        
            //go through every account until you get a valid outcome
            foreach (PlayerAccount Account in PlayerList)
            {
                if(Account.getUsername() == Username && Account.getPassword() == Password)
                {
                    OutputAccount = Account;
                    break;
                }
            }

            return OutputAccount;

        
        }

        public PlayerAccount AccountViaID(int ID)
        {
            //init a new player list
            List<PlayerAccount> PlayerList = new List<PlayerAccount>();

            //get the playeraccounts from the JSON file
            PlayerList = JSONCommands.DeSerializePlayerAccounts();

            //This means that if an account isnt found then it returns the null error account.
            PlayerAccount OutputAccount = new PlayerAccount(-1, "null error", "");

            //go through every account until you get a valid outcome
            foreach (PlayerAccount Account in PlayerList)
            {
                if (Account.getID() == ID)
                {
                    OutputAccount = Account;
                    break;
                }
            }

            return OutputAccount;
        }

        //true : logged in correctly
        //false : login failed
        public bool Login(string Username, string Password, ref PlayerAccount Account)
        {


            //gets account via the details given to it
            Account = AccountViaDetails(Username, Password);

            //check if account is valid. ID -1 means its an invalid account.
            if (Account.getID() == -1)
            {
                MessageBox.Show("Account Not Found.");

                //this sets the current account to a blank account to prevent future errors.
                Account = new PlayerAccount();

                return false;
            }
            else
            {
                MessageBox.Show("Logged Into Account: " + Account.getUsername());
            }
            return true;

        }

        public void Logout()
        {

        }


        //Account Stuff


        //true : created correctly
        //false : creation failed
        public bool CreateAccount(string Username, string Password)
        {
            string AllowedCharsUN = "abcdefghijklmnopqrstuvwxyz1234567890-_ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string AllowedCharsPW = "abcdefghijklmnopqrstuvwxyz1234567890-_!@#$%^&*()ABCDEFGHIJKLMNOPQRSTUVWXYZ";


            //-----------VALIDATION-----------------

            //loop through each character in the username
            foreach (char c in Username)
            {
                //ensure there are no special characters
                if (!AllowedCharsUN.Contains(c))
                {
                    MessageBox.Show("Username Contains Special Character");
                    return false;
                }
            }

            //loop through each character in password
            foreach (char c in Password)
            {
                //ensure there are no special characters
                if (!AllowedCharsPW.Contains(c))
                {
                    MessageBox.Show("Password Contains Disallowed Character");
                    return false;
                }
            }

            //Length Checks

            if (Username.Length > 15 || Username.Length < 4)
            {
                MessageBox.Show("Username Not In Size Range");
                return false;
            }

            if (Password.Length > 20 || Password.Length < 1)
            {
                MessageBox.Show("Password Not In Size Range");
                return false;
            }


            //-------------CREATE ACCOUNT------------

            List<PlayerAccount> AccountList = new List<PlayerAccount>();
            AccountList = JSONCommands.DeSerializePlayerAccounts();


            int HighestID = 0;

            //get highest ID
            foreach(PlayerAccount Account in AccountList)
            {
                if (Account.getID() > HighestID)
                {
                    HighestID = Account.getID();
                }
            }

            HighestID++;

            //create new account with the users inputs
            PlayerAccount newAccount = new PlayerAccount(HighestID, Username, Password);

            //add this account to the JSON file
            AccountList.Add(newAccount);
            JSONCommands.SerializePlayerAccounts(AccountList);

            return true;

        }

        public void ReturnPlayerStats()
        {

        }

        public void SwapAccount()
        {

        }

        public void DeleteAccount()
        {

        }

        public void EditDetails()
        {

        }

        public void ClearAccountData()
        {

        }

    }
}
