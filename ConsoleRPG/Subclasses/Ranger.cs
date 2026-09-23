using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleRPG.Subclasses
{
    internal class Ranger : Character
    {

        protected override string AttackType => "bullet";

        public Ranger(string name, float health, float maxHealth)
                : base(name, health, maxHealth) { }

        public override void ShowAttackMessage()
        {
            Console.WriteLine($"{_name} is such a good ranger!");
        }
    }
}
