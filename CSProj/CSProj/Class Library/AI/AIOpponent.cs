using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSProj.Class_Library.AI
{
    public class AIOpponent
    {
        private int ELO { get; set; }

        public int Difficulty = 0;
        //0 - really easy
        //1 - easy
        //2 - medium
        //3 - hard
        //4 - difficult
        //5 - really difficult

        public void setELO(int _Elo)
        {
            ELO = _Elo;
        }

        public int returnELO()
        {
            return ELO;
        }
        public void setDifficulty(int _difficulty)
        {
            Difficulty = _difficulty;
        }
        public void findDifficulty()
        {
            if (ELO < 125)
            {
                Difficulty = 0;
            }
            else if (ELO < 250)
            {
                Difficulty = 1;
            }
            else if (ELO < 500)
            {
                Difficulty = 2;
            }
            else if (ELO < 700)
            {
                Difficulty = 3;
            }
            else if (ELO < 900)
            {
                Difficulty = 4;
            }
            else
            {
                Difficulty = 5;
            }
        }

    }
}
