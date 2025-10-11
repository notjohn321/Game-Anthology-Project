using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Windows;
using System.IO;

namespace CSProj.Class_Library.Accounts
{
    internal class JSONCommands
    {
        public void SerializeClass(List<PlayerAccount> list)
        {

            string accountFile = "AccountFile.json";
            string JSONFile = "";
            foreach (var account in list)
            {
                JSONFile = JsonSerializer.Serialize(account);
                
            }

            MessageBox.Show(JSONFile);

        }
    }
}
