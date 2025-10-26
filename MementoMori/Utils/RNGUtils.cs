using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class RNGUtils
{
    Random rnd = new Random();

    int diceMax = 7, diceMin = 1;
    public int rollDice()
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        int rolledNumber = rnd.Next(diceMin, diceMax);
        playRollingSequence();
        Console.Write($"\n****************\n Rolled a {rolledNumber}\n**************** \n");
        Console.ForegroundColor = ConsoleColor.White;

        return rolledNumber;
    }

    void playRollingSequence()
    {
        for (int i = 0; i <= 2; i++)
        {
            Console.Write(".");
            Thread.Sleep(1000);
        }

    }

    public int generateRNG(int Max, int Min)
    {
        return rnd.Next(Min, Max);
    }
}

