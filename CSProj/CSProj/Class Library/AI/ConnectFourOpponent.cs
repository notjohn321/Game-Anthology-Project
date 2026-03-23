using CSProj.Class_Library.Trees.Connect_Four;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSProj.Class_Library.AI
{
    public class ConnectFourOpponent : AIOpponent
    {
        private ConnectFourBoardTree boardTree = new ConnectFourBoardTree();
        public void CarryOutMove()
        {
            boardTree.GenerateTreeThread(Difficulty);
            
        }
    }
}
