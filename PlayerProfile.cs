using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Дзшка
{
    internal class PlayerProfile
    {
        private string playername;
        private int maxlevel;
        private int score;

        public PlayerProfile(string playername, int maxlevel, int score)
        {
            this.playername = playername;
            this.maxlevel = maxlevel;
            this.score = score;
        }

        public string PlayerName { get { return playername; }}
        public int MaxLevel
        {
            get => maxlevel;
            set => maxlevel = value;
        }
        public int Score
        {
            get => score;
            set => score = value;
        }

        public int MaxxLevel(int maxlevel)
        {
            if (maxlevel >= 1 && maxlevel<=5) {  return maxlevel; }
            else return 1;
        }
    }
}
