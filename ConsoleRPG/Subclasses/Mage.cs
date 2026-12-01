using ConsoleRPG.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleRPG.Subclasses
{
    internal class Mage : Character
    {

        protected override string AttackType => "spell";

        public Mage(string name, float maxHealth)
                : base(name, maxHealth) { }

        public override void AttackMessage()
        {
            Console.WriteLine($"{DisplayName} is such a good mage!");
        }
    }
}
