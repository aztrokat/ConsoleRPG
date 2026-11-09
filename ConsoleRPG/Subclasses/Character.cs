using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ConsoleRPG.Subclasses
{
    abstract class Character : IDamagable, IAttackable
    {
        private string Name { get; }
        public float Health { get; protected set; }
        protected float MaxHealth { get; }
        
        protected abstract string AttackType { get; } // Overriden in children

        public Character(string name, float health, float maxHealth)
        {
            if (Validator.IsNameValid(name))
            {
                Name = name;
            }

            if (maxHealth > 0)
            {
                MaxHealth = maxHealth;
            }
            else MaxHealth = 100;

            Health = MaxHealth;
        }

        protected void ShowMessage(string message, float points = 0)
        {
            Console.WriteLine($"{message} {points:0.0}");
        }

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


        // Common attack method for all characters
        // Attack-specific behavior is provided by ShowAttackMessage()
        public void Attack(IDamagable target, float points)
        {
            if (Validator.ArePointsValid(points, 0.2f, MaxHealth))
            {
                // If the target is already dead before the attack, the message shows
                if (!IDamagable.IsAlive(target))
                {
                    Console.WriteLine($"{target.Name} is unconscious and cannot be attacked.");
                }
                else
                {
                    // Executes if the target is alive before being attacked
                    ShowMessage($"""{Name} attacks {target.Name} with {AttackType}.\nDamage points caused:""", points);
                    target.GetDamage(points);

                    // Shows attack message if the target is still alive
                    if (IDamagable.IsAlive(target)) ShowAttackMessage();
                }
            }
            else ShowMessage("Unsuccessful attack.");
        }

        public abstract void ShowAttackMessage(); // Overriden in children

    }

    interface IAttackable
    {

    }

    interface IDamagable
    {
        public float Health { get; protected set; }
        public float MaxHealth { get; }

        // Method of taking damage
        protected void GetDamage(float points)
        {
            Health -= points;

            // Death check
            if (!IsAlive(this))
            {
                OnDead();
            }
        }

        // Static method of vitality check
        static bool IsAlive(IDamagable target)
        {
            return target.Health > 0;
        }

        // Method of character dying
        protected void OnDead()
        {
            Health = 0; //In case health is negative, it becomes 0
        }

        // Health getter in percentage form
        public string GetHealth()
        {
            var healthPercentage = (Health / MaxHealth) * 100;
            return $"{healthPercentage:0.0}%";

        }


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
