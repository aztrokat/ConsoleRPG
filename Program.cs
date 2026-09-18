using System;

class Program {
  static void Main()
  {
    Warrior diluc = new Warrior("Diluc", 100, 100);
    Archer fatuiAgent = new Archer("Ivan", 100, 120);
     
    diluc.Attack(fatuiAgent, 15);
    Console.WriteLine();
    
    fatuiAgent.Attack(diluc, 99);
    Console.WriteLine();
    
    fatuiAgent.Attack(diluc, 10);
    Console.WriteLine();
    
    Console.WriteLine($"{diluc.GetName()}\'s health is {diluc.GetHealth()}");
    Console.WriteLine($"{fatuiAgent.GetName()}\'s health is {fatuiAgent.GetHealth()}");
    Console.WriteLine();
    
    for(int i = 0; i < 2; i++) {
        fatuiAgent.Heal(30);
        Console.WriteLine();
    }
    
    for(int i = 0; i < 12; i++) {
        diluc.Attack(fatuiAgent, 10);
        Console.WriteLine();
    }
    
    diluc.Attack(fatuiAgent, 10);
    
  }
}

// TODO Add experience points
// TODO Add character levels and stats upgrades
// TODO Refine interpolation for long text using triple quotes
// TODO Revise my code according to The Style Convention
// TODO Put test code in Main() to the seperate method Test()
// TODO Turn the program into .sln file (Visual Studio) and split the classes
// TODO Make ShowAttackMessage() in Character class abstract

abstract class Character {
    protected string _name;
    private float _health;
    private float _maxHealth;
    protected abstract string AttackType { get; } // Overwritten in children
    
    public Character(string name, float health, float maxHealth) {
        if (IsNameValid(name)) {
            _name = name;
        }
        
        if (maxHealth > 0) {
            _maxHealth = maxHealth;
        }
        else _maxHealth = 100;
        
        if (health > 0 && health <= maxHealth) {
            _health = health;
        }
        else _health = _maxHealth;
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
        else return "Invalid name";
    }
    
    // Health getter in percentage form
    public string GetHealth() {
        var healthPercentage = (_health / _maxHealth) * 100;
        return $"{healthPercentage:0.0}%";
        
    }
    
    protected bool IsAlive() {
        return _health > 0;
    }
    
    protected void ShowMessage(string message, float points = 0) {
        Console.WriteLine($"{message} {points:0.0}");
    }
    
    // Healing method
    public void Heal(float points) {
        if( ArePointsValid(points, 0.3f) )
        {
            _health += points;
            
            if (_health > _maxHealth) {
                points -= (_health - _maxHealth);
                _health = _maxHealth;
            }
            
            ShowMessage($"{_name} has healed themselves.\nCurrent health: {_health}.\nHealth points restored: ", points);
        }
        else Console.WriteLine($"Unsuccessful healing");
        
    }
    
    // Method of character dying
    protected void OnDead() {
        _health = 0; //In case health is negative, it becomes 0
        ShowMessage($"{_name} has been knocked down.\nUse health potion to revive.\nCurrent health is", _health);
    }
    
    // Method of taking damage
    protected void GetDamage(float points) {
        _health -= points;
            
        // Death check
        if (!IsAlive()) {
            OnDead();
        }
    }
    
    // Common attack method for all characters
    // Attack-specific behavior is provided by ShowAttackMessage()
    public void Attack(Character target, float points) {
        if( ArePointsValid(points, 0.2f) )
        {
            // If the target is already dead before the attack, the message shows
            if( !target.IsAlive() ) {
                Console.WriteLine($"{target._name} is unconcious and cannot be attacked.");
            }
            else {
                // Executes if the target is alive before being attacked
                ShowMessage($"{_name} attacks {target._name} with {AttackType}.\nDamage points caused:", points);
                target.GetDamage(points);

                // Shows attack message if the target is still alive
                if(target.IsAlive()) ShowAttackMessage();
            }
        }
        else ShowMessage("Unsuccessful attack.");
    }
    
    public virtual void ShowAttackMessage() { } // Overwritten in children
    
}


class Warrior : Character {
    
    protected override string AttackType => "sword";
    
    public Warrior(string name, float health, float maxHealth)
            : base(name, health, maxHealth) { }
    
    public override void ShowAttackMessage() {
        Console.WriteLine($"{_name} is such a good swordsman!");
    }
}


class Mage : Character {
    
    protected override string AttackType => "spell";
    
    public Mage(string name, float health, float maxHealth)
            : base(name, health, maxHealth) { }
    
    public override void ShowAttackMessage() {
        Console.WriteLine($"{_name} is such a good mage!");
    }
}


class Archer : Character {
    
    protected override string AttackType => "arrow";
    
    public Archer(string name, float health, float maxHealth)
            : base(name, health, maxHealth) { }
    
    public override void ShowAttackMessage() {
        Console.WriteLine($"{_name} is such a good archer!");
    }
}

class Ranger : Character {
    
    protected override string AttackType => "bullet";
    
    public Ranger(string name, float health, float maxHealth)
            : base(name, health, maxHealth) { }
    
    public override void ShowAttackMessage() {
        Console.WriteLine($"{_name} is such a good ranger!");
    }
}