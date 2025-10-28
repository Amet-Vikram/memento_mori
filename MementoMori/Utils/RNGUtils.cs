using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class RNGUtils
{
    Random rnd = new Random();
    ColorPal cp = new ColorPal();

    int diceMax = 7, diceMin = 1;

    public int getDiceMax() => diceMax;
    public int getDiceMin() => diceMin;
    public int rollDice()
    {
        int rolledNumber = rnd.Next(diceMin, diceMax);
        playRollingSequence();
        cp.WriteBlue($"\n****************\n Rolled a {rolledNumber}\n**************** \n");

        return rolledNumber;
    }

    public int rollTwoDice()
    {
        int rolledFirst = rnd.Next(diceMin, diceMax);
        int rolledSecond = rnd.Next(diceMin, diceMax);
        playRollingSequence();
        cp.WriteBlue($"\n****************\n Rolled a {rolledFirst} and a {rolledSecond}\n**************** \n");

        return rolledFirst + rolledSecond;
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

