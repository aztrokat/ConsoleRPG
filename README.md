# ConsoleRPG
## A small turn-based RPG in the console (C#, OOP focused)
This project is a console C# application created as an object-oriented programming (OOP) training assignment. I decided to go beyond the original requirements and build a complete turn-based RPG system inside the console.

Before making my first commit, I maintained four separate versions of this application locally. Before setting up the repository, I wanted to learn how GitHub works, how to design a clean class diagram, and how to write a proper README file.

### In this application, you will find the following core OOP implementations
* Subclasses designed around a parent class
* An abstract base class serving as a template for its children
* Derived classes (children) inheriting constructors, methods, and fields from the parent class
* Method and property overriding in child classes

**For developers:** These files are intended to be imported into a standard C# Console Application project as an architectural foundation.

### New Features

* Added a new `Ranger` class derived from `Character`.
* Added `bullet` as the `Ranger` attack type.
* Added a `Ranger`-specific `ShowAttackMessage()` implementation.
* Added an additional attack test after the target has been defeated.

### Fixes

* Fixed the logic for handling attacks against unconscious targets.
* The unconscious-target message is now displayed only when the target was already unconscious before the attack.
* Fixed the incorrect behavior from Version 2, where the unconscious-target message could appear after the target was defeated by the current attack.
* Improved comments describing the target state check and `ShowAttackMessage()` behavior.

### Known Issues

* The constructor still checks `health <= maxHealth` instead of `health <= _maxHealth`.
* `_name`, `_health`, and `_maxHealth` are still `protected`, which weakens encapsulation.
* `ShowAttackMessage()` is still a `virtual` method with an empty implementation instead of an `abstract` method.
* There is a typo: `unconcious` should be `unconscious`.
* `Heal()` can report `0` health restored when the character is already at maximum health.
* `ArePointsValid()` uses a strict `<` comparison, so a value exactly equal to the limit is considered invalid.
* The `Warrior`, `Mage`, `Archer`, and `Ranger` classes contain duplicated structure.
