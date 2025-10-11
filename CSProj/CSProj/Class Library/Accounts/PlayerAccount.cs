using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSProj.Class_Library.Accounts
{
    internal class PlayerAccount
    {
        public int ID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

        public PlayerAccount(int _ID, string _UN, string _PW)
        {
            ID = _ID;
            Username = _UN;
            Password = _PW;
        }
    }
}
