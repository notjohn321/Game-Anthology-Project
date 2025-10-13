using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Windows;
using System.IO;
using System.Text.Json.Serialization;

namespace CSProj.Class_Library.Accounts
{
    internal class JSONCommands
    {
        public void SerializeClass(List<PlayerAccount> list)
        {
            //at home
            string accountFile = "C:\\Users\\lubis\\Documents\\GitHub\\CSProject\\CSProj\\CSProj\\Class Library\\Accounts\\AccountFile.json";

            //at school
            //string accountFile = "H:\\19NLub-gtihub\\CSProject\\CSProj\\CSProj\\Class Library\\Accounts\\AccountFile.json";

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

        public List<PlayerAccount> DeSerializeClass()
        {
            //at home
            string accountFile = "C:\\Users\\lubis\\Documents\\GitHub\\CSProject\\CSProj\\CSProj\\Class Library\\Accounts\\AccountFile.json";

            //at school
            //string accountFile = "H:\\19NLub-gtihub\\CSProject\\CSProj\\CSProj\\Class Library\\Accounts\\AccountFile.json";
            string JSONString = "";

            JSONString = File.ReadAllText(accountFile);

            //JSONSerializer needs the Type, and the exact JSON string, so I had to read all text from the account file.
            var List = JsonSerializer.Deserialize<List<PlayerAccount>>(JSONString);
            
            return List;
        }

    }

    
}
