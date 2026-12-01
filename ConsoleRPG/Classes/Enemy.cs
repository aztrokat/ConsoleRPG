using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleRPG.Classes
{
    public enum EnemyKind { Slime, Thief, Dragon, Fatui }

    internal class Enemy : Entity
    {
        public EnemyKind Kind { get; }

        public Enemy(EnemyKind kind, float maxHealth) : base(maxHealth)
        {
            Kind = kind;
            DisplayName = Kind.ToString();
        }

        protected override bool CanAttack(Entity target) => target is Character;

    }
}
