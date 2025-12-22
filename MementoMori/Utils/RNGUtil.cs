
public class RNGUtil<T>
{
    Random rnd = new Random();
    ColorPal cp = new ColorPal();

    int diceMax = 7, diceMin = 1;

    List<T> randomElementList = new List<T>();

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

    public void loadList(List<T> elementList) 
    {
        randomElementList = elementList;
    }

    public T getRandomElement(List<T> elementList) 
    {
        loadList(elementList);

        return generatePseudoElement(elementList);
    }

    public T generatePseudoElement(List<T> elementList)
    {

        int randomIndex = rnd.Next(0, elementList.Count);

        Console.WriteLine($"Random Index {randomIndex}");

        T randomElement = elementList[randomIndex];

        elementList.RemoveAt(randomIndex);
        return randomElement;
    }
}

