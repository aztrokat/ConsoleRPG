using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleRPG.Subclasses
{
    internal class Warrior : Character
    {

        protected override string AttackType => "sword";

        public Warrior(string name, float health, float maxHealth)
                : base(name, health, maxHealth) { }

        public override void ShowAttackMessage()
        {
            Console.WriteLine($"{_name} is such a good swordsman!");
        }
    }
}
