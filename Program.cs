abstract class Character {
    private string _name;
    private float _health;
    private float _maxHealth;
    protected abstract string _attackType { get; } // Overwritten in children
    
    public Character(string name, float health, float maxHealth) {
        if (IsNameValid(name)) {
            _name = name;
        }
        
        if (maxHealth > 0) {
            _maxHealth = maxHealth;
        }
        
        if (health > 0 && health <= maxHealth) {
            _health = health;
        }
    }
    
    // Method for name validation
    protected bool IsNameValid(string name) {
        if (!string.IsNullOrEmpty(name)) {
            return true;
        }
        else return false;
    }
    
    protected bool ArePointsValid(float points, float coefficient) {
        return (points > 0) && (points < _maxHealth * coefficient);
    }
    
    // Name setter method
    public void SetName(string name) {
        if (IsNameValid(name)) {
            _name = name;
        }
    }
    
    // Name getter method
    public string GetName() {
        if (IsNameValid(_name)) {
            return _name;
        }
    }
    
    // Health getter in percentage form
    public string GetHealth() {
        if (_health != null && _maxHealth != null) {
            var healthPercentage = (_health / _maxHealth) * 100;
            return $"{healthPercentage:0.0}%";
        }
    }
    
    // Method of character dying
    protected void OnDead() {
        _health = 0; //In case health is negative, it becomes 0
        ShowMessage(@"{_name} is knocked down.
                      Use health potion to revive.
                      Current health is", _health);
    }
    
    // Also the string marker of the action type can be added to parameters
    protected void ShowMessage(string message, float points = 0) {
        Console.WriteLine($"{message} {points:0.0}");
    }
    
    // Method of taking damage
    public void GetDamage(float points) {
        if ( ArePointsValid(points, 0.4) )
        {
            _health -= points;
            
            // Character dies if health <= 0
            if (_health <= 0) {
                OnDead();
            }
        }
        else ShowMessage($"{_name} dodges.\nDamage taken:");
    }
    
    // Healing method
    public void ToHeal(float points) {
        if( ArePointsValid(points, 0.3) )
        {
            _health += points;
            ShowMessage(@"{_name} has healed themselves.
                          Current health: {_health}.
                          Health points restored:", points);
        }
        else ShowMessage(@"Unsuccessful healing.
                           Current health: {_health}.
                           Health points restored:", points);
        
    }
    
    // Method of attacking an other character. Will be overwritten in children
    public void Attack(Character attackedChar, float points) {
        if( ArePointsValid(points, 0.2) )
        {
            if(attackedChar._health > 0) {
                attackedChar._health -= points;
                ShowMessage($"{_name} attacks {attackedChar._name} with {_attackType}.\nDamage points caused:", points);
                ShowAttackMessage();
            }
            
            if (attackedChar._health <= 0) {
                attackedChar.OnDead();
                ShowMessage($"{_name} knocked down {attackedChar._name}!\nDamage points caused:", points);
            }
        }
        else ShowMessage($"Unsuccessful attack. {attackedChar._name} dodged.\nDamage points caused:");
    }
    
    public virtual void ShowAttackMessage() { //Will be overwritten in children
        return;
    }
    
}


class Warrior : Character {
    
    protected override string _attackType => "sword";
    
    public Warrior(string name, float health, float maxHealth)
            : base(name, health, maxHealth) { }
    
    public override void ShowAttackMessage() {
        Console.WriteLine($"{_name} is such a good swordsman!");
    }
}


class Mage : Character {
    
    protected override string _attackType => "spell";
    
    public Mage(string name, float health, float maxHealth)
            : base(name, health, maxHealth) { }
    
    public override void ShowAttackMessage() {
        Console.WriteLine($"{_name} is such a good mage!");
    }
}


class Archer : Character {
    
    protected override string _attackType => "arrow";
    
    public Archer(string name, float health, float maxHealth)
            : base(name, health, maxHealth) { }
    
    public override void ShowAttackMessage() {
        Console.WriteLine($"{_name} is such a good archer!");
    }
}