using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DuelLC
{
    internal class CarefulEnemyStrategy: IEnemyAttackStrategy
    {
        private int damage = 8;
        private string name = "Careful";
        public int Damage
        {
            get {  return damage; }
        }

        public string GetStrategyName()
        {
            return name;
        }
        public int GetEnemyDamage(int roundIndex, int enemyHp, int playerHp)
        {
            return damage;
        }
        public CarefulEnemyStrategy()
        {

        }
    }
}
