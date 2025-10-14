using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CSProj.Class_Library.Accounts
{
    public class PlayerAccount
    {
        //player account attributes
        [JsonPropertyName("ID")] public int ID { get; set; }
        [JsonPropertyName("Username")] public string Username { get; set; }
        [JsonPropertyName("Password")] public string Password { get; set; }

        //this constructor without parameters is required for deserialization.
        public PlayerAccount() { }
        public PlayerAccount(int _ID, string _UN, string _PW)
        {
            ID = _ID;
            Username = _UN;
            Password = _PW;
        }

        //get commands
        public int getID()
        {
            return ID;
        }
        public string getUsername()
        {
            return Username;
        }
        public string getPassword()
        {
            return Password;
        }


    }
}