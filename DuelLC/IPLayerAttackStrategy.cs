using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DuelLC
{
    internal interface IPLayerAttackStrategy
    {
        int GetPlayerDamage(int roundIndex, int playerHp, int enemyHp);
    }
}
