using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DuelLC
{

    public delegate void DamageModifier(ref int damage, DamageContext context);
    public class PlayerDamagePipeline
    {
        public event DamageModifier? Modifiers;

        public void Apply(ref int damage, DamageContext context)
        {
            Modifiers?.Invoke(ref damage, context);
        }
    }
}
