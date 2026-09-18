# ConsoleRPG
## A small turn-based RPG in the console (C#, OOP focused)
This project is a console C# application created as an object-oriented programming (OOP) training assignment. I decided to go beyond the original requirements and build a complete turn-based RPG system inside the console.

Before making my first commit, I maintained four separate versions of this application locally. Before setting up the repository, I wanted to learn how GitHub works, how to design a clean class diagram, and how to write a proper README file.

### In this application, you will find the following core OOP implementations
* Subclasses designed around a parent class
* An abstract base class serving as a template for its children
* Derived classes (children) inheriting constructors, methods, and fields from the parent class
* Method and property overriding in child classes
## Current Project State
Please note that this initial version contains only core class structures and data models (`Character` and its subclasses). It does not include a `Main` method or an executable loop yet.

**For developers:** These files are intended to be imported into a standard C# Console Application project as an architectural foundation.

### New Features

* Added `IsAlive()` to centralize character state checking.
* Added a dedicated `GetDamage()` method for handling damage and death.
* Added health overflow protection to `Heal()`.
* Added a default `maxHealth` value of `100` for invalid maximum health input.
* Added repeated attack and healing tests using `for` loops.
* Renamed `ToHeal()` to `Heal()`.
* Renamed `_attackType` to `AttackType`.

### Fixes

* Removed incorrect `null` checks for `float` fields in `GetHealth()`.
* Fixed `GetName()` so that it always returns a value.
* Moved the death check from `Attack()` to `GetDamage()`.
* Refactored `Attack()` to use `GetDamage()` instead of directly modifying the target's health.
* Added a check to prevent attacking a character who is already unconscious.
* Improved separation of responsibilities between attack, damage, and death handling.

### Known Issues

* The constructor checks `health <= maxHealth` instead of `health <= _maxHealth`, which can cause incorrect health initialization when an invalid `maxHealth` is provided.
* The `"is unconscious and cannot be attacked"` message is displayed when the target dies from the current attack, rather than when an already unconscious character is attacked.
* Attacking an already unconscious character currently produces no message.
* `ShowAttackMessage()` is `virtual` with an empty implementation; it could be `abstract` if every derived class is required to override it.
* `_name`, `_health`, and `_maxHealth` were changed from `private` to `protected`, which provides derived classes with more access than they currently require and weakens encapsulation.
