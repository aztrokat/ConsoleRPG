# ConsoleRPG
## A small turn-based RPG in the console (C#, OOP focused)
This project is a console C# application created as an object-oriented programming (OOP) training assignment. I decided to go beyond the original requirements and build a complete turn-based RPG system inside the console.

### In this application, you will find the following core OOP implementations
* Subclasses designed around a parent class
* An abstract base class serving as a template for its children
* Derived classes (children) inheriting constructors, methods, and fields from the parent class
* Method and property overriding in child classes
* Custom namespaces (directories)

## Class diagram
<img src="CharacterDiagram.png" width=620>

**For developers:** The program can be opened via .slnx file

## Changelog

### Refactoring
* Added the abstract base class `Entity` for `Character` and `Enemy`; shared logic (`Attack()`, `TakeDamage()`, `Health`) now lives there.
* Added the static `Validator` class for data validation.
* Added the `EnemyKind` enum (`Slime`, `Thief`, `Dragon`, `Fatui`) to distinguish enemy types.
* Added the abstract method `CanAttack()` to `Entity`. Each derived class defines its valid targets, so characters can no longer attack other characters, and enemies can no longer attack other enemies.
* Replaced the `IsAlive(float health)` method with the read-only property `Entity.IsAlive`.
* Renamed `GetDamage()` to `TakeDamage()`.
* Removed unused methods: `SetName()` and `GetName()`.

### Game Rules
* `Health` is no longer set through the `Entity` constructor: a new entity always starts with `Health` equal to `MaxHealth`.
* An attacker must now be alive to attack.

### Output Fixes
* Fixed the typo in the "has healed themselves" message.
* Removed `ShowAttackMessage()` from `Attack()`.
* Temporarily removed the `ShowMessage()` call from `OnDead()`.

### UML Diagram
* Added the `EnemyKind` enumeration and the static `Validator` class, and linked them to the classes that use them.
* Fixed access modifiers, getters, and setters in the main classes and their subclasses.

### Known Issues
* Attack messages are hard-coded and don't show the real names of the attacker and the target.
* `OnDead()` currently prints no message.