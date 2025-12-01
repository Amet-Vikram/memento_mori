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
        cp.PlayRollingSequence(ConsoleColor.White);
        cp.WriteLnBlue($"\n****************\n Rolled a {rolledNumber}\n**************** \n");

        return rolledNumber;
    }

    public int rollTwoDice()
    {
        int rolledFirst = rnd.Next(diceMin, diceMax);
        int rolledSecond = rnd.Next(diceMin, diceMax);
        cp.PlayRollingSequence(color: ConsoleColor.White);
        cp.WriteLnBlue($"\n****************\n Rolled a {rolledFirst} and a {rolledSecond}\n**************** \n");

        return rolledFirst + rolledSecond;
    }

    public int generateRNG(int Max, int Min)
    {
        return rnd.Next(Min, Max + 1);
    }
}

