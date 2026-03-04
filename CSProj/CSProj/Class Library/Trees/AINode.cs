using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSProj.Class_Library.Trees
{
    public class AINode
    {
        //stores the forwards and backwards pointers
        public int BackwardPointer { get; set; }
        public List<int> ForewardsPointer = new List<int>();


        //determines which depth it's at.
        public int DepthOfNode { get; set; }
        //score of the node
        public int NodeScore { get; set; } = 0;

        //also stores the griddata
        public object[,] gridData { get; set; }

        
    }
}
