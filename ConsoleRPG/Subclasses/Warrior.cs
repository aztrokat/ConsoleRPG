using ConsoleRPG.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleRPG.Subclasses
{
    internal class Warrior : Character
    {

        protected override string AttackType => "sword";

        public Warrior(string name, float maxHealth)
                : base(name, maxHealth) { }

        public override void AttackMessage()
        {
            Console.WriteLine($"{DisplayName} is such a good swordsman!");
        }
    }
}
