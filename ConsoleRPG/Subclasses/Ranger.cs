using ConsoleRPG.Classes;
using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleRPG.Subclasses
{
    internal class Ranger : Character
    {

        protected override string AttackType => "bullet";

        public Ranger(string name, float maxHealth)
                : base(name, maxHealth) { }

        public override void AttackMessage()
        {
            Console.WriteLine($"{DisplayName} is such a good ranger!");
        }
    }
}
