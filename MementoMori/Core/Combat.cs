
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
    Lost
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

    Menus menu = new Menus();
    ColorPal cp = new ColorPal();
    RNGUtils dice = new RNGUtils();


    GestureMatchResult resolveConflict()
    {
        Console.WriteLine("<=============>");
        Console.WriteLine("Pick a gesture:");
        int pGestureChoice = menu.viewAndReadMenu(MenuType.AtkGesture);

        int mGestureChoice = monster.pickGesture();

        // Match player's gesture with that of Monster's.
        // Print Choices
        printGestureDecisions(pGestureChoice, mGestureChoice);

        if (menu.GestureChoices[pGestureChoice] == menu.GestureChoices[mGestureChoice]) return GestureMatchResult.Tie;

        if (menu.GestureChoices[pGestureChoice] == menu.sRock)
        {
            if (menu.GestureChoices[mGestureChoice] == menu.sPaper) return GestureMatchResult.Lost;
            return GestureMatchResult.Won;
        }
        else if (menu.GestureChoices[pGestureChoice] == menu.sPaper)
        {
            if (menu.GestureChoices[mGestureChoice] == menu.sScissors) return GestureMatchResult.Lost;
            return GestureMatchResult.Won;
        }
        else if (menu.GestureChoices[pGestureChoice] == menu.sScissors)
        {
            if (menu.GestureChoices[mGestureChoice] == menu.sRock) return GestureMatchResult.Lost;
            return GestureMatchResult.Won;
        }
        Console.WriteLine("<=============>");

        return GestureMatchResult.Tie;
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
            // TODO: Implement the logic to buuff stats
            // Show Items and run sequence
            int pItemChoice = menu.viewAndReadMenu(MenuType.Item);

            menu.ItemChoices[pItemChoice].resolveDidConsume();
        }
    }

    void printGestureDecisions(int pGestureIndex, int mGestureIndex)
    {
        //cp.WriteLnRed("\n\n     ==\r\n     ||_________________________\r\nOOOOO||________________________/\r\n     ||\r\n     ==");
        cp.WriteGreen($"{menu.GestureChoices[pGestureIndex]} {Emoji.X} ");
        cp.PlayRollingSequence(color: null);
        cp.WriteGreen($"{menu.GestureChoices[mGestureIndex]}\n");
        //cp.WriteLnRed("     ==\r\n     ||_________________________\r\nOOOOO||________________________/\r\n     ||\r\n     ==");
    }

    public CombatResult enterLoop()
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