using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DuelLC
{
    internal class LightPlayerAttackStrategy: IPLayerAttackStrategy
    {
        private int damage = 10;
        public int GetPlayerDamage(int roundIndex, int playerHp, int enemyHp)
        {
            return 10;
        }
    }
}
