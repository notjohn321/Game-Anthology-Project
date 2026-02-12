using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Windows;
using System.IO;
using System.Text.Json.Serialization;
using CSProj.Class_Library.Accounts.Statistics;

namespace CSProj.Class_Library.Accounts
{
    internal class JSONCommands
    {
        //PLAYERACCOUNT.cs STUFF
        public void SerializePlayerAccounts(List<PlayerAccount> list)
        {

            string accountFile = "Class Library/Accounts/AccountFile.json";

            string JSONFile = "[ \n"; //the [ is required to start an array to prevent issues.

            int index = 0;
            int last = list.Count - 1;
            
            foreach (var account in list) //serializes all the accounts
            {

                JSONFile += JsonSerializer.Serialize(account);
                
                if(index != last) //to ensure no trailing commas
                {
                    JSONFile += ", \n";
                }
                else
                {
                    JSONFile += "\n";
                }
                index++;

            }
            
            //ends array
            JSONFile += "]";

            //writes the JSON text to the Account File
            File.WriteAllText(accountFile, JSONFile);

            //test message
            MessageBox.Show(JSONFile);

        }

        public List<PlayerAccount> DeSerializePlayerAccounts()
        {
            string accountFile = "Class Library/Accounts/AccountFile.json";

            string JSONString = "";

            JSONString = File.ReadAllText(accountFile);

            //JSONSerializer needs the Type, and the exact JSON string, so I had to read all text from the account file.
            var List = JsonSerializer.Deserialize<List<PlayerAccount>>(JSONString);
            
            return List;
        }

        //PLAYERSTATS.cs STUFF

        public void SerializePlayerStats(List<PlayerStats> list)
        {

            string statsFile = "Class Library/Accounts/Statistics/StatsFile.json";

            string JSONFile = "[ \n"; //the [ is required to start an array to prevent issues.

            int index = 0;
            int last = list.Count - 1;

            foreach (var account in list) //serializes all the accounts
            {

                JSONFile += JsonSerializer.Serialize(account);

                if (index != last) //to ensure no trailing commas
                {
                    JSONFile += ", \n";
                }
                else
                {
                    JSONFile += "\n";
                }
                index++;

            }

            //ends array
            JSONFile += "]";

            //writes the JSON text to the Account File
            File.WriteAllText(statsFile, JSONFile);

            //test message
            MessageBox.Show(JSONFile);

        }

        public List<PlayerStats> DeSerializePlayerStats()
        {
            string statsFile = "Class Library/Accounts/Statistics/StatsFile.json";
            string JSONString = "";

            JSONString = File.ReadAllText(statsFile);

            //JSONSerializer needs the Type, and the exact JSON string, so I had to read all text from the account file.
            var List = JsonSerializer.Deserialize<List<PlayerStats>>(JSONString);

            return List;
        }

    }

    
}
