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

            PlayerAccount OutputAccount = null;
        
            //go through every account until you get a valid outcome
            foreach (PlayerAccount Account in PlayerList)
            {
                if(Account.getUsername() == Username && Account.getPassword() == Password)
                {
                    OutputAccount = Account;
                    break;
                }
            }

            if (OutputAccount == null)
            {
                OutputAccount = new PlayerAccount(-1,"null error","");
            }
            return OutputAccount;

        
        }

        public void AccountViaID()
        {

        }

        public void Login()
        {
            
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
