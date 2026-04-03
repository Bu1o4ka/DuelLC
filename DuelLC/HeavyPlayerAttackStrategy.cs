using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DuelLC
{
    internal class HeavyPlayerAttackStrategy: IPLayerAttackStrategy
    {
        private int _base = 12;
        private int strength = 5;
        private int step;

        public int _Base
        {
            get { return _base; }
        }

        public int Strength
        {
            get { return strength; }
        }
        public HeavyPlayerAttackStrategy(int step = 2)
        {
            this.step = step;
        }

        public int GetPlayerDamage(int roundIndex, int playerHp, int enemyHp)
        {
            return _base + strength * step;
        }
    }
}
