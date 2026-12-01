using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ConsoleRPG.Classes
{
    internal abstract class Entity
    {
        public float Health { get; protected set; }
        public float MaxHealth { get; }

        public string DisplayName { get; protected set; }

        public bool IsAlive => Health > 0;

        public Entity(float maxHealth)
        {
            if (maxHealth > 0)
            {
                MaxHealth = maxHealth;
            }
            else MaxHealth = 100;

            Health = MaxHealth;
        }

        protected abstract bool CanAttack(Entity target);

        // Common attack method for all characters
        // Attack-specific behavior is provided by ShowAttackMessage()
        public void Attack(Entity target, float points)
        {
            if (Validator.ArePointsValid(points, 0.2f, MaxHealth) && IsAlive && CanAttack(target))
            {
                // If the target is already dead before the attack, the message shows
                if (!target.IsAlive)
                {
                    Console.WriteLine($"{target.DisplayName} is unconscious and cannot be attacked.");
                }
                else
                {
                    // Executes if the target is alive before being attacked
                    ShowMessage($"{DisplayName} attacks the {target.DisplayName}.\nDamage points caused:", points);
                    target.TakeDamage(points);

                }
            }
            else ShowMessage("Unsuccessful attack.");
        }


        // Method of taking damage
        public void TakeDamage(float points)
        {
            Health -= points;

            // Death check
            if (!IsAlive)
            {
                OnDead();
            }
        }

        // Method of character dying
        protected void OnDead()
        {
            Health = 0; //In case health is negative, it becomes 0
            // Add ShowMessage()
        }

        // Health getter in percentage form
        public string HealthRatio()
        {
            return $"{Health}/{MaxHealth}";
        }

        protected void ShowMessage(string message, float points = 0)
        {
            Console.WriteLine($"{message} {points:0.0}");
        }
        
    }
}