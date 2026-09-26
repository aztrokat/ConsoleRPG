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

## Fixes

### Encapsulation Improvements
* Moved the `_name` field in the `Character` class back to `private`.
* The `Character` class and its subclasses now access the character's name safely using the `GetName()` method instead of reading the field directly.

### Method Refactoring
* Updated `GetHealth()` to return raw health values as an array in a `[ _health, _maxHealth ]` format.
* Renamed `ShowMessage()` to `Message()`. It now accepts only the text string. This method was simplified to improve readability and allow universal deployment across all action types without restricted string construction.
* Renamed `ShowAttackMessage()` to `AttackMessage()`.
	
### Output & Syntax Fixes
* Fixed string interpolation formatting within multi-line string literals (triple quotes).

### UML Diagram Updates
* Updated method names and parameters across the entire diagram to accurately match the new code base.
* Switched the `_name` field access modifier from protected to private.

## Known Issues

### Encapsulation
* `_health` and `_maxHealth` fields can still be accessed directly within the class scope, requiring property refactoring.