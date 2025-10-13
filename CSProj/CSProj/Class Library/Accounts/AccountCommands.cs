using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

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
            PlayerList = JSONCommands.DeSerializeClass();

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
            PlayerList = JSONCommands.DeSerializeClass();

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
        public bool Login(string Username, string Password)
        {
            PlayerAccount Account = new PlayerAccount();

            //gets account via the details given to it
            Account = AccountViaDetails(Username, Password);

            //check if account is valid. ID -1 means its an invalid account.
            if (Account.getID() == -1)
            {
                MessageBox.Show("Account Not Found.");
                return false;
            }
            else
            {
                MessageBox.Show("Logged Into Account: " + Account.getUsername());
                //account = account and initialize all the data stuffs
            }
            return true;

        }

        public void Logout()
        {

        }

        //Account Stuff
        public void CreateAccount()
        {

        }

        public void CreateGuestAccount()
        {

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
