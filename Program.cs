using System;
using ConsoleRPG.Subclasses;

class Program
{
    static void Main()
    {
        Test();
    }

    static void Test()
    {
        Warrior diluc = new Warrior("Diluc", 100, 100);
        Archer fatuiAgent = new Archer("Ivan", 100, 120);

        diluc.Heal(5);
        diluc.Attack(fatuiAgent, 15);
        Console.WriteLine();

        fatuiAgent.Attack(diluc, 99);
        Console.WriteLine();

        fatuiAgent.Attack(diluc, 10);
        Console.WriteLine();

        Console.WriteLine($"{diluc.GetName()}\'s health is {diluc.GetHealth()[0]}");
        Console.WriteLine($"{fatuiAgent.GetName()}\'s health is {fatuiAgent.GetHealth()[0]}");
        Console.WriteLine();

        for (int i = 0; i < 2; i++)
        {
            fatuiAgent.Heal(30);
            Console.WriteLine();
        }

        for (int i = 0; i < 12; i++)
        {
            diluc.Attack(fatuiAgent, 10);
            Console.WriteLine();
        }

        diluc.Attack(fatuiAgent, 10);
    }

}

// TODO Add experience points
// TODO Add character levels and stats upgrades
// TODO Revise my code according to The Style Convention