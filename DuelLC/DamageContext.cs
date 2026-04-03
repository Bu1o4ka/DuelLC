using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DuelLC
{
    public class DamageContext
    {
        private int roundIndex; 
        private int enemyHp; 
        private int playerHp; 
        private int strength; 

        public int RoundIndex 
        { 
            get { return roundIndex; } 
        }

        public int EnemyHp 
        {
           get { return enemyHp; } 
        }

        public int PlayerHp 
        { 
            get { return playerHp; } 
        }

        public int Strength 
        {
            get { return strength; } 
        }

        public DamageContext(int roundIndex, int enemyHp, int playerHp, int strength = 5)
        {
            this.roundIndex = roundIndex;
            this.enemyHp = enemyHp;
            this.playerHp = playerHp;
            this.strength = strength;
        }
    }
}
