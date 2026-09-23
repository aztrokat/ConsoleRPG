using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleRPG.Subclasses
{
    abstract class Character
    {
        protected string _name;
        private float _health;
        private float _maxHealth;
        protected abstract string AttackType { get; } // Overriden in children

        public Character(string name, float health, float maxHealth)
        {
            if (IsNameValid(name))
            {
                _name = name;
            }

            if (maxHealth > 0)
            {
                _maxHealth = maxHealth;
            }
            else _maxHealth = 100;

            if (health > 0 && health <= _maxHealth)
            {
                _health = health;
            }
            else _health = _maxHealth;
        }

        // Method for name validation
        protected bool IsNameValid(string name)
        {
            if (!string.IsNullOrEmpty(name))
            {
                return true;
            }
            else return false;
        }

        protected bool ArePointsValid(float points, float coefficient)
        {
            return (points > 0) && (points <= _maxHealth * coefficient);
        }

        // Name setter method
        public void SetName(string name)
        {
            if (IsNameValid(name))
            {
                _name = name;
            }
        }

        // Name getter method
        public string GetName()
        {
            if (IsNameValid(_name))
            {
                return _name;
            }
            else return "Invalid name";
        }

        // Health getter in percentage form
        public string GetHealth()
        {
            var healthPercentage = (_health / _maxHealth) * 100;
            return $"{healthPercentage:0.0}%";

        }

        protected bool IsAlive()
        {
            return _health > 0;
        }

        protected void ShowMessage(string message, float points = 0)
        {
            Console.WriteLine($"{message} {points:0.0}");
        }

        // Healing method
        public void Heal(float points)
        {
            if (ArePointsValid(points, 0.3f))
            {
                
                if(_health == _maxHealth)
                {
                    Console.WriteLine($"{_name} has full health\n");
                }
                else
                {
                    _health += points;

                    if (_health > _maxHealth)
                    {
                        points -= (_health - _maxHealth);
                        _health = _maxHealth;
                    }

                    ShowMessage($"{_name} has healed themselves.\nCurrent health: {_health}.\nHealth points restored: ", points);
                }

            }
            else Console.WriteLine("Unsuccessful healing");

        }

        // Method of character dying
        protected void OnDead()
        {
            _health = 0; //In case health is negative, it becomes 0
            ShowMessage($"{_name} has been knocked down.\nUse health potion to revive.\nCurrent health is", _health);
        }

        // Method of taking damage
        protected void GetDamage(float points)
        {
            _health -= points;

            // Death check
            if (!IsAlive())
            {
                OnDead();
            }
        }

        // Common attack method for all characters
        // Attack-specific behavior is provided by ShowAttackMessage()
        public void Attack(Character target, float points)
        {
            if (ArePointsValid(points, 0.2f))
            {
                // If the target is already dead before the attack, the message shows
                if (!target.IsAlive())
                {
                    Console.WriteLine($"{target._name} is unconscious and cannot be attacked.");
                }
                else
                {
                    // Executes if the target is alive before being attacked
                    ShowMessage($"""{_name} attacks {target._name} with {AttackType}.\nDamage points caused:""", points);
                    target.GetDamage(points);

                    // Shows attack message if the target is still alive
                    if (target.IsAlive()) ShowAttackMessage();
                }
            }
            else ShowMessage("Unsuccessful attack.");
        }

        public abstract void ShowAttackMessage(); // Overriden in children

    }
}
