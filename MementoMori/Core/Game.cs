using System.Numerics;

public enum CombatResult
{
    Won,
    Lost,
    Tie
}

public class Game
{
    RNGUtils dice = new RNGUtils();
    Menus menu = new Menus();
    ColorPal cp = new ColorPal();
    Emoji emoji = new Emoji();

    // MONSTER
    Monster monster = new Monster("RADAHRR");

    // PLAYER
    Player player = new Player("Hero");

    public CombatResult resolveConflict()
    {
        Console.WriteLine("<=============>");
        Console.WriteLine("Pick a gesture:");
        int pGestureChoice = menu.viewAndReadMenu(MenuType.AtkGesture);

        int mGestureChoice = monster.pickGesture();

        // Match player's gesture with that of Monster's.
        // Print Choices
        printGestureDecisions(pGestureChoice, mGestureChoice);

        if (menu.GestureChoices[pGestureChoice] == menu.GestureChoices[mGestureChoice]) return CombatResult.Tie;

        if (menu.GestureChoices[pGestureChoice] == menu.sRock)
        {
            if (menu.GestureChoices[mGestureChoice] == menu.sPaper) return CombatResult.Lost;
            return CombatResult.Won;
        }
        else if (menu.GestureChoices[pGestureChoice] == menu.sPaper)
        {
            if (menu.GestureChoices[mGestureChoice] == menu.sScissors) return CombatResult.Lost;
            return CombatResult.Won;
        }
        else if (menu.GestureChoices[pGestureChoice] == menu.sScissors)
        {
            if (menu.GestureChoices[mGestureChoice] == menu.sRock) return CombatResult.Lost;
            return CombatResult.Won;
        }
        Console.WriteLine("<=============>");

        return CombatResult.Tie;
    }

    void resolveParry()
    {
        cp.WriteLnYellow("You parried the attack.");
        cp.WriteLnWhite("Pick a contingency:");
        int pContChoice = menu.viewAndReadMenu(MenuType.Contingencies);

        if (menu.ContingencyChoices[pContChoice] == menu.sPunish)
        {
            // TODO: EXPLAIN THE PLAYER WHAT HAPPENED !!
            // Run Dice sequence and do direct damage
            int diceRoll = dice.rollDice();
            if (diceRoll == 1 || diceRoll == 6)
            {
                monster.takeDamage(player.getAttack());
            }
        }
        if (menu.ContingencyChoices[pContChoice] == menu.sUseItem)
        {
            // Show Items and run sequence
            int pItemChoice = menu.viewAndReadMenu(MenuType.Item);

            menu.ItemChoices[pItemChoice].resolveDidConsume();
        }
    }

    public void run()
    {
        registerPlayer();

        bool didWin = false;
        Console.WriteLine($"\n\nFight {monster.Name}\n\n");
        while (!didWin)
        {
            CombatResult result = resolveConflict();

            switch (result)
            {
                case CombatResult.Won:
                    int pAtkPoints = player.getAttack();
                    monster.takeDamage(pAtkPoints);
                    // Show on console
                    cp.WriteLnWhite($"\nYou Did {pAtkPoints} damage.");
                    cp.WriteLnWhite($"Monster stats {monster.getMonsterStats()}\n");
                    break;
                case CombatResult.Lost:
                    int mAtkPoints = monster.getAttack();
                    player.takeDamage(mAtkPoints);
                    // Show on console
                    cp.WriteLnWhite($"\nYou took {mAtkPoints} damage");
                    cp.WriteLnWhite($"Your stats {player.getPlayerStats()}\n");
                    break;
                case CombatResult.Tie:
                    // Resolve Tie .. 
                    resolveParry();
                    break;
            }

            //Console.ReadKey();
            //int roll = game.dice.rollDice();
            if (monster.getHealth() < 0 || player.getHealth() < 0)
            {
                didWin = true;
            }
        }

        Console.WriteLine("You Won!!!");
    }

    void registerPlayer()
    {
        Console.WriteLine("Welcome to a wild adventure!!");

        Console.WriteLine("\nWhat's your character called?");
        string? playerName = null;

        while (playerName == null)
        {
            Console.Write("\nEnter name: ");
            playerName = Console.ReadLine();
            if (playerName == null)
            {
                Console.WriteLine("Invalid Name, try again.");
            }
        }
        // PLAYER
        player = new Player(playerName);
        Console.WriteLine($"Here are initial your stats: {player.getPlayerStats()}");
    }

    void printGestureDecisions(int pGestureIndex, int mGestureIndex)
    {
        //cp.WriteLnRed("\n\n     ==\r\n     ||_________________________\r\nOOOOO||________________________/\r\n     ||\r\n     ==");
        cp.WriteGreen($"{menu.GestureChoices[pGestureIndex]} {Emoji.X} ");
        cp.PlayRollingSequence(color: null);
        cp.WriteGreen($"{menu.GestureChoices[mGestureIndex]}\n");
        //cp.WriteLnRed("     ==\r\n     ||_________________________\r\nOOOOO||________________________/\r\n     ||\r\n     ==");
    }
}   