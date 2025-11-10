using CSProj.Class_Library.Accounts.Statistics;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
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
        public bool Login(string Username, string Password, ref PlayerAccount Account, ref PlayerStats Stats)
        {

            //gets account via the details given to it
            Account = AccountViaDetails(Username, Password);

            //check if account is valid. ID -1 means its an invalid account.
            if (Account.getID() == -1)
            {
                MessageBox.Show("Account Not Found.");

                //this sets the current account to a blank account to prevent future errors.
                Account = new PlayerAccount();
                Stats = new PlayerStats();

                return false;
            }
            else
            {
                //then gets the relevant statistics of the Valid account
                Stats = ReturnPlayerStats(ref Account);

                MessageBox.Show("Logged Into Account: " + Account.getUsername());
            }
            return true;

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

            List<PlayerStats> StatsList = new List<PlayerStats>();
            StatsList = JSONCommands.DeSerializePlayerStats();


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
            PlayerStats newStats = new PlayerStats(HighestID);

            //add this account to the JSON file
            AccountList.Add(newAccount);
            JSONCommands.SerializePlayerAccounts(AccountList);

            StatsList.Add(newStats);
            JSONCommands.SerializePlayerStats(StatsList);

            return true;

        }

        public PlayerStats ReturnPlayerStats(ref PlayerAccount _account)
        {
            //make a null error stats class (aka. ID of -1)
            PlayerStats nullStats = new PlayerStats(-1);

            List<PlayerStats> statsList = new List<PlayerStats>();
            statsList = JSONCommands.DeSerializePlayerStats();

            //go through each PlayerStats class in the list
            foreach (PlayerStats stat in statsList)
            {
                //once you find the correct account
                if (stat.getID() == _account.getID())
                {
                    //return that
                    return stat;
                }
            }
            //otherwise, return a null error.
            return nullStats;

        }

        //checks if the attributes of two objects of PlayerAccount match.
        public bool AccountsMatch(PlayerAccount account1, PlayerAccount account2)
        {
            //if the username, password or ID dont match, then they arent the same and should return false.
            if(account1.getUsername() != account2.getUsername())
            {
                return false;
            } else if (account1.getPassword() != account2.getPassword())
            {
                return false;
            } else if (account1.getID() != account2.getID())
            {
                return false;
            }

            return true;
        }

        public void SwapAccount()
        {

        }

        public void DeleteAccount(PlayerAccount currentAccount)
        {
            //total list of players
            List<PlayerAccount> playerList = new List<PlayerAccount>();
            playerList = JSONCommands.DeSerializePlayerAccounts();

            //total list of stats
            List<PlayerStats> playerStats = new List<PlayerStats>();
            playerStats = JSONCommands.DeSerializePlayerStats();

            //new lists that will be saved
            List<PlayerAccount> newPlayerList = new List<PlayerAccount>();
            List<PlayerStats> newStatsList = new List<PlayerStats>();


            foreach (PlayerAccount account in playerList)
            {
                //if the current account isnt the same as the one in the full list
                if (AccountsMatch(currentAccount, account) == false) 
                {
                    //add it to the new list
                    newPlayerList.Add(account);
                }

                //this then ensures that the current account isnt in the new account list, aka basically deleting it.
            }

            foreach(PlayerStats stats in playerStats)
            {
                if (stats.getID() != currentAccount.getID()) //if the ID's dont match [not linked to current account]
                {
                    //then add the stats to the new list
                    newStatsList.Add(stats);
                }

                //this then ensures that the current stats linked to that account isnt in the new stats list, which deletes it.
            }

            //serialize these lists back into the file.
            JSONCommands.SerializePlayerStats(newStatsList);
            JSONCommands.SerializePlayerAccounts(newPlayerList);


        }

        public bool EditDetails(string UN, string PW, PlayerAccount currentAccount)
        {
            string AllowedCharsUN = "abcdefghijklmnopqrstuvwxyz1234567890-_ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            string AllowedCharsPW = "abcdefghijklmnopqrstuvwxyz1234567890-_!@#$%^&*()ABCDEFGHIJKLMNOPQRSTUVWXYZ";


            //-----------VALIDATION-----------------

            //loop through each character in the username
            foreach (char c in UN)
            {
                //ensure there are no special characters
                if (!AllowedCharsUN.Contains(c))
                {
                    MessageBox.Show("Username Contains Special Character");
                    return false;
                }
            }

            //loop through each character in password
            foreach (char c in PW)
            {
                //ensure there are no special characters
                if (!AllowedCharsPW.Contains(c))
                {
                    MessageBox.Show("Password Contains Disallowed Character");
                    return false;
                }
            }

            //Length Checks

            if (UN.Length > 15 || UN.Length < 4)
            {
                MessageBox.Show("Username Not In Size Range");
                return false;
            }

            if (PW.Length > 20 || PW.Length < 1)
            {
                MessageBox.Show("Password Not In Size Range");
                return false;
            }


            //---------------SAVING DETAILS-----------------

            //updated account
            PlayerAccount newDetailsAccount = currentAccount;

            List<PlayerAccount> accountList = JSONCommands.DeSerializePlayerAccounts();
            List<PlayerAccount> newAccountsList = new List<PlayerAccount>();

            //find where the current account is in the list of players, and replace it with the updated details

            foreach(PlayerAccount account in accountList)
            {
                if (AccountsMatch(account, currentAccount))
                {
                    newDetailsAccount.Username = UN;
                    newDetailsAccount.Password = PW;
                    newAccountsList.Add(newDetailsAccount);
                }
                else
                {
                    newAccountsList.Add(account);
                }
            }

            //save that updated list
            JSONCommands.SerializePlayerAccounts(newAccountsList);

            return true;
        }

        public void ClearAccountData(PlayerAccount currentAccount)
        { 
            //full stats list
            List<PlayerStats> playerStats = JSONCommands.DeSerializePlayerStats();

            //new stats list which will be saved
            List<PlayerStats> newStatsList = new List<PlayerStats>();

            foreach(PlayerStats stats in playerStats) //loop through each account's statistics
            {

                if(stats.getID() != currentAccount.getID()) //if its not our current account, leave that data alone
                {
                    newStatsList.Add(stats);
                }
                else //otherwise, add a blank stats file
                {
                    //the PlayerStats constructor when it just has ID makes a blank stats class with that ID.
                    newStatsList.Add(new PlayerStats(stats.getID()));

                }
            }

            //save the list
            JSONCommands.SerializePlayerStats(newStatsList);


        }

    }
}
