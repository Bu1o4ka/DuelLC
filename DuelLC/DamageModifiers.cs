using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DuelLC
{
    public static class DamageModifiers
    {
        public static void ApplyBonusIfEnemyLow(ref int damage, DamageContext context)
        {
            if (context.EnemyHp < 30)
            {
                damage += 5;
            } 
        }

        public static void ApplyPenaltyIfPlayerLow(ref int damage, DamageContext context)
        {
            if (context.PlayerHp < 40)
            {
                if (damage - 3 >= 1)
                {
                    damage -= 3;
                }
                else
                {
                    damage = 1;
                }

            }
        }
    }
}
