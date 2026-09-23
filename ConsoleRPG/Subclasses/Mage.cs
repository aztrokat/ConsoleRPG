using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleRPG.Subclasses
{
    internal class Mage : Character
    {

        protected override string AttackType => "spell";

        public Mage(string name, float health, float maxHealth)
                : base(name, health, maxHealth) { }

        public override void ShowAttackMessage()
        {
            Console.WriteLine($"{_name} is such a good mage!");
        }
    }
}
