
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
        Console.WriteLine("<=============>");
        Console.WriteLine("Pick a gesture:");
        int pGestureChoice = input.showAndPickAnItem(choiceUtil.gestureChoices);

        int mGestureChoice = monster.pickGesture();

        List<string> gestureChoices = choiceUtil.gestureChoices;

        // Match player's gesture with that of Monster's.
        // Print Choices
        printGestureDecisions(pGestureChoice, mGestureChoice);

        if (gestureChoices[pGestureChoice] == gestureChoices[mGestureChoice]) return GestureMatchResult.Tie;

        if (gestureChoices[pGestureChoice] == choiceUtil.sRock)
        {
            if (gestureChoices[mGestureChoice] == choiceUtil.sPaper) return GestureMatchResult.Lost;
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
        Console.WriteLine("<=============>");

        return GestureMatchResult.Tie;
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

            choiceUtil.itemChoices[pItemChoice].resolveDidConsume();
        }
    }

    void printGestureDecisions(int pGestureIndex, int mGestureIndex)
    {
        //cp.WriteLnRed("\n\n     ==\r\n     ||_________________________\r\nOOOOO||________________________/\r\n     ||\r\n     ==");
        cp.WriteGreen($"{choiceUtil.gestureChoices[pGestureIndex]} {Emoji.X} ");
        cp.PlayRollingSequence(color: null);
        cp.WriteGreen($"{   choiceUtil.gestureChoices[mGestureIndex]}\n");
        //cp.WriteLnRed("     ==\r\n     ||_________________________\r\nOOOOO||________________________/\r\n     ||\r\n     ==");
    }

    public CombatResult enterCombatLoop()
    {

        bool didWin = false;
        Console.WriteLine($"\n\nFight {monster.Name}\n\n");
        CombatResult combatResult = CombatResult.Lost;
        while (!didWin)
        {
            GestureMatchResult result = resolveConflict();

            switch (result)
            {
                case GestureMatchResult.Won:
                    int pAtkPoints = player.getAttack();
                    monster.takeDamage(pAtkPoints);
                    // Show on console
                    cp.WriteLnWhite($"\nYou Did {pAtkPoints} damage.");
                    cp.WriteLnWhite($"Monster stats {monster.getMonsterStats()}\n");
                    break;
                case GestureMatchResult.Lost:
                    int mAtkPoints = monster.getAttack();
                    player.takeDamage(mAtkPoints);
                    // Show on console
                    cp.WriteLnWhite($"\nYou took {mAtkPoints} damage");
                    cp.WriteLnWhite($"Your stats {player.getPlayerStats()}\n");
                    break;
                case GestureMatchResult.Tie:
                    // Resolve Tie .. 
                    resolveParry();
                    break;
            }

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
        }

        return combatResult;
    }
}