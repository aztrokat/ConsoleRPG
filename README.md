# ConsoleRPG
## A small turn-based RPG in the console (C#, OOP focused)
This project is a console C# application created as an object-oriented programming (OOP) training assignment. I decided to go beyond the original requirements and build a complete turn-based RPG system inside the console.

Before making my first commit, I maintained four separate versions of this application locally. Before setting up the repository, I wanted to learn how GitHub works, how to design a clean class diagram, and how to write a proper README file.

### In this application, you will find the following core OOP implementations
* Subclasses designed around a parent class
* An abstract base class serving as a template for its children
* Derived classes (children) inheriting constructors, methods, and fields from the parent class
* Method and property overriding in child classes

## Class diagram
<img src="CharacterDiagram.png" width=580>

**For developers:** These files are intended to be imported into a standard C# Console Application project as an architectural foundation.

### New Features

* Created a UML class diagram representing the current class structure.

### Fixes

* Changed `_health` and `_maxHealth` from `protected` to `private`, improving encapsulation.
* Added comments explaining the purpose of several methods and sections of the code.
* Added a comment explaining why health is explicitly set to `0` in `OnDead()`.

### Known Issues

* The constructor still checks `health <= maxHealth` instead of `health <= _maxHealth`.
* `_name` is still `protected`, allowing derived classes to access it directly.
* `ShowAttackMessage()` is still `virtual` with an empty implementation instead of `abstract`.
* There is a typo: `unconcious` should be `unconscious`.
* `ArePointsValid()` uses a strict `<` comparison, so a value exactly equal to the limit is considered invalid.
* `Heal()` can report `0` health restored when the character is already at maximum health.
* The `Warrior`, `Mage`, `Archer`, and `Ranger` classes still contain duplicated structure.
* Test code is still located directly inside `Main()`.
* All classes are still contained in a single source file.
* The project has not yet been converted into a `.sln` solution.
