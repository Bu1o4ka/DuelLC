using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace DuelLC
{
    internal class RandomEnemyStrategy: IEnemyAttackStrategy
    {
        private int damage = (new int[3] { 10, 12, 14 })[new Random(12345).Next(0,3)];
        private string name = "Random";

        public int Damage
        {
            get { return damage; }
        }


        public string GetStrategyName()
        {
            return name;
        }
        public int GetEnemyDamage(int roundIndex, int enemyHp, int playerHp)
        {
            return damage;
        }

        public RandomEnemyStrategy()
        {

        }
    }
}
