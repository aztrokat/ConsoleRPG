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

## Known issues
* **Scope Modification:** Incorrect access modifier for the `_name` field (prevents subclasses from reading it directly).
* **Missing Return Paths:** Methods `GetName()` and `GetHealth()` fail to return a value under certain conditional branches.
* **Syntax Typos:** String interpolation (`$`) is missing on multi-line text strings, causing them to print raw variable placeholders.
* **Logic/Value Flaws:** Minor value scaling imbalances within the validation methods.
* **Overhealing Bug:** Characters can heal points past their designated maximum health value.
* **Targeting Dead Entities:** The attack loop allows dead characters to still take damage and be targeted.
