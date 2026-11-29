using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ConsoleRPG.Classes
{
    abstract class Character : Entity
    {
        public string Name { get; }
        
        protected abstract string AttackType { get; } // Overriden in children

        public Character(string name, float maxHealth) : base(maxHealth)
        {
            if (Validator.IsNameValid(name))
            {
                Name = name;
            }
        }

        protected override bool CanAttack(Entity target) => target is Enemy;

        // Healing method
        public void Heal(float points)
        {
            if (Validator.ArePointsValid(points, 0.3f, MaxHealth))
            {
                
                if(Health == MaxHealth)
                {
                    Console.WriteLine($"{Name} has full health\n");
                }
                else
                {
                    Health += points;

                    if (Health > MaxHealth)
                    {
                        points -= (Health - MaxHealth);
                        Health = MaxHealth;
                    }

                    ShowMessage($"{Name} have healed themselves.\nCurrent health: {Health}.\nHealth points restored: ", points);
                }

            }
            else Console.WriteLine("Unsuccessful healing");

        }

        public abstract void AttackMessage(); // Overriden in children

    }


    public static class Validator
    {

        // Method for name validation
        public static bool IsNameValid(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                return true;
            }
            else return false;
        }

        public static bool ArePointsValid(float points, float coefficient, float maxHealth)
        {
            return (points > 0) && (points <= maxHealth * coefficient);
        }

    }
}
