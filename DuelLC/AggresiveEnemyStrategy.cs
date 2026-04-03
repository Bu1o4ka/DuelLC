using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DuelLC
{
    internal class AggresiveEnemyStrategy: IEnemyAttackStrategy
    {
        private int damage = 15;
        private string name = "Aggresive";

        public string Name { get { return name; } }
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
        public AggresiveEnemyStrategy() { }
    }
}
