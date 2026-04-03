using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DuelLC
{
    internal interface IEnemyAttackStrategy
    {
        string GetStrategyName();
        int GetEnemyDamage(int roundIndex, int enemyHp, int playerHp);
    }
}
