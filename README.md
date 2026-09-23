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
<img src="CharacterDiagram.png" width=580>

**For developers:** The program can be opened via .slnx file

### New Features

* Created a `.gitignore` file
* Turned the program into `.slnx` file (Visual Studio) and splited the classes

### Fixes

* When the character is already at maximum health, `Heal()` now reports a message and doesn't provide healing
* Fixed strict `<` comparison in `ArePointsValid()`
* Corrected the typo `unconscious`
* Made `ShowAttackMessage()` in `Character` class abstract
* Made `ShowAttackMessage()` in `Character` class abstract in the UML diagram
* Placed test code in `Main()` to the seperate method `Test()`
* `Character` constructor now checks `health <= _maxHealth` instead of `health <= maxHealth`

### Known Issues

* `_name` is still `protected`, allowing derived classes to access it directly.