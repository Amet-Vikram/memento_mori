
using System.Numerics;
using System.Threading;

public enum GestureMatchResult
{
    Won,
    Lost,
    Tie
}

public enum CombatResult
{
    Won,
    Lost // Allow player to loose once, because of something he was given at the beginning of adventure
}
public class Combat 
{
    public Combat(Player player, Monster monster)
    { 
        this.player = player;
        this.monster = monster;
    }

    Player player;
    Monster monster;

    Input input = new Input(); 
    ColorPal cp = new ColorPal();
    RNGUtils dice = new RNGUtils();
    ChoiceUtil choiceUtil = new ChoiceUtil();

    GestureMatchResult resolveConflict() 
    {
        cp.WriteLnYellow("\n<=======================================>");
        cp.WriteLnYellow("Pick a gesture:");
        int pGestureChoice = input.showAndPickAnItem(choiceUtil.gestureChoices, clearConsole: false);

        int mGestureChoice = monster.pickGesture();

        List<string> gestureChoices = choiceUtil.gestureChoices;
        //GestureMatchResult result = GestureMatchResult.Tie;

        // Match player's gesture with that of Monster's.
        // Print Choices
        printGestureDecisions(pGestureChoice, mGestureChoice);

        if (gestureChoices[pGestureChoice] == gestureChoices[mGestureChoice]) return  GestureMatchResult.Tie;

        if (gestureChoices[pGestureChoice] == choiceUtil.sRock)
        {
            if (gestureChoices[mGestureChoice] == choiceUtil.sPaper) return  GestureMatchResult.Lost;
            return GestureMatchResult.Won;
        }
        else if (gestureChoices[pGestureChoice] == choiceUtil.sPaper)
        {
            if (gestureChoices[mGestureChoice] == choiceUtil.sScissors) return GestureMatchResult.Lost;
            return GestureMatchResult.Won;
        }
        else if (gestureChoices[pGestureChoice] == choiceUtil.sScissors)
        {
            if (gestureChoices[mGestureChoice] == choiceUtil.sRock) return GestureMatchResult.Lost;
            return GestureMatchResult.Won;
        }

        return GestureMatchResult.Tie; ;
    }

    void resolveParry()
    {
        List<string> contingencyChoices = choiceUtil.contingencyChoices;
        cp.WriteLnYellow("You parried the attack.");
        cp.WriteLnWhite("Pick a contingency:");
        int pContChoice = input.showAndPickAnItem(choiceUtil.contingencyChoices);

        if (contingencyChoices[pContChoice] == choiceUtil.sPunish)
        {
            // TODO: EXPLAIN THE PLAYER WHAT HAPPENED !!
            // Run Dice sequence and do direct damage
            int diceRoll = dice.rollDice();
            if (diceRoll == 1 || diceRoll == 6)
            {
                monster.takeDamage(player.getAttack());
            }
        }
        if (contingencyChoices[pContChoice] == choiceUtil.sUseItem)
        {
            // TODO: Implement the logic to buuff stats
            // Show Items and run sequence
            int pItemChoice = input.showAndPickAnItem(choiceUtil.itemChoices.Select(o => o.Name).ToList());

            choiceUtil.itemChoices[pItemChoice].resolveUsage();
        }
    }

    void printGestureDecisions(int pGestureIndex, int mGestureIndex)
    {
        //cp.WriteLnRed("\n\n     ==\r\n     ||_________________________\r\nOOOOO||________________________/\r\n     ||\r\n     ==");
        cp.WriteGreen($"\n{choiceUtil.gestureChoices[pGestureIndex]} {Emoji.X} ");
        cp.PlayRollingSequence(color: null);
        cp.WriteGreen($"{   choiceUtil.gestureChoices[mGestureIndex]}\n");
        //cp.WriteLnRed("     ==\r\n     ||_________________________\r\nOOOOO||________________________/\r\n     ||\r\n     ==");
    }

    public CombatResult enterCombatLoop()
    {

        bool didWin = false;
        CombatResult combatResult = CombatResult.Lost;
        int noOfTurns = 0;
        bool shieldUp = false;
        while (!didWin)
        {
            Console.Clear();
            // TODO: Implement a better way to show player and monster stats
            printStats(shieldUp);
            GestureMatchResult result = resolveConflict();
            

            if (player.HasShield) 
            {
                if (noOfTurns % 4 == 0)
                {
                    shieldUp = true;
                }
            }

            switch (result)
            {
                case GestureMatchResult.Won:
                    int pAtkPoints = player.getAttack();
                    monster.takeDamage(pAtkPoints);
                    // Show on console
                    cp.WriteLnWhite($"\nYou Did {pAtkPoints} damage.");
                    //cp.WriteLnWhite($"Monster stats {monster.getMonsterStats()}\n");
                    break;
                case GestureMatchResult.Lost:

                    if (shieldUp) // Has shield
                    {
                        cp.WriteLnWhite($"Gaurded");
                        shieldUp = false;
                    }
                    else 
                    {
                        int mAtkPoints = monster.getAttack();
                        player.takeDamage(mAtkPoints);
                        // Show on console
                        cp.WriteLnWhite($"You took {mAtkPoints} damage");
                    }
                    break;
                case GestureMatchResult.Tie:
                    // Resolve Tie .. 
                    resolveParry();
                    break;
            }

            //cp.WriteLnWhite($"\nYour stats: \t{player.getPlayerStats()}\n");
            //cp.WriteLnWhite($"Monster stats: \t{monster.getMonsterStats()}\n");



            // Player Lost the combat;
            if (player.getHealth() < 0)
            {
                didWin = true;
            }

            // Player won the combat
            if (monster.getHealth() <= 0)
            {
                didWin = true;
                combatResult = CombatResult.Won;
            }

            cp.WriteLnYellow("\n<=======================================>");
            cp.WriteLnGray("...Press any key to continue");
            Console.ReadKey();
            noOfTurns++;
        }

        return combatResult;
    }

    void printStats(bool showShield)
    {
        string shield = showShield ? Emoji.Blue_Heart : "";
        cp.WriteLnBlue("========================================Stats========================================");
        Console.WriteLine("{0,-8} | {1,-30} | {2,-30}|", "", player.Name, monster.Name);
        Console.WriteLine("{0,-8} | {1,-30} | {2,-30}|", "Health", player.Health + shield, monster.Health);
        Console.WriteLine("{0,-8} | {1,-30} | {2,-30}|", "Attack", player.Attack, monster.Attack);

        //cp.WriteLnBlue($"\t{player.Name}\t{monster.Name}");
        //cp.WriteLnBlue($"Health:\t{player.Health + shield}\t{monster.Health}");
        //cp.WriteLnBlue($"Attack:\t{player.Attack}\t{monster.Attack}");
        cp.WriteLnBlue("=====================================================================================");
    }
}