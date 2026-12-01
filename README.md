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
* Renamed `HealthPercent()` to `HealthRatio()`. It now returns health in the `[health]/[maxHealth]` format.
* Added the `DisplayName` property to `Entity`. Each derived class provides its own name, so messages can show who is acting.

### UML Diagram
* Updated `Entity`: renamed `HealthPercent()` to `HealthRatio()` and added `DisplayName`.

### Known Issues
* `OnDead()` currently prints no message.