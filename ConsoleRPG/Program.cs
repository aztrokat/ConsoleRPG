using System;
using ConsoleRPG.Subclasses;
using ConsoleRPG.Classes;

class Program
{
    static void Main()
    {
        Test();
    }

    static void Test()
    {
        Warrior diluc = new Warrior("Diluc", 100);
        Enemy fatuiAgent = new Enemy(EnemyKind.Fatui, 120);

        diluc.Heal(5);
        diluc.Attack(fatuiAgent, 15);
        Console.WriteLine();

        fatuiAgent.Attack(diluc, 99);
        Console.WriteLine();

        fatuiAgent.Attack(diluc, 10);
        Console.WriteLine();

        Console.WriteLine($"{diluc.DisplayName}\'s health is {diluc.Health}/{diluc.MaxHealth}");
        Console.WriteLine($"{fatuiAgent.Kind.ToString()}\'s health is {fatuiAgent.Health}/{fatuiAgent.MaxHealth}");
        Console.WriteLine();

        for (int i = 0; i < 12; i++)
        {
            diluc.Attack(fatuiAgent, 10);
            Console.WriteLine();
        }

        diluc.Attack(fatuiAgent, 10);
    }

}
