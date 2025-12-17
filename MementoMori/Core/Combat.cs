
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
        gestureChoices.AddRange([sRock, sPaper, sScissors]);
        contingencyChoices.AddRange([sPunish, sUseItem]);
    }

    Player player;
    Monster monster;

    Input input = new Input(); 
    ColorPal cp = new ColorPal();
    RNGUtils dice = new RNGUtils();

    // Gestures
    string sRock = $"{Emoji.Mount_Fuji} Rock";
    string sPaper = $"{Emoji.Scroll} Paper";
    string sScissors = $"{Emoji.Scissors} Scissors";

    // Contingencies
    string sPunish = "Punish";
    string sUseItem = "Use Item";

    // Available items during combat
    Items[] itemChoices = {
        new HealthFlask(name :"Small Health Flask", description: "Heal 10", rollTarget: 2, buffValue: 10),
        new HealthFlask(name: "Large Health Flask", description: "Heal 20", rollTarget: 4, buffValue: 20),
        new StrengthPotion(name: "Sharpen Weapon", description: "Add 10 Damage", rollTarget: 9, buffValue: 10),
        new StrengthPotion(name: "Focus", description: "Add 5 Damage", rollTarget: 6, buffValue: 5)
    };

    List<string> gestureChoices = [];
    List<string> contingencyChoices = [];

    GestureMatchResult resolveConflict() 
    {
        Console.WriteLine("<=============>");
        Console.WriteLine("Pick a gesture:");
        int pGestureChoice = input.showAndPickAnItem(gestureChoices);

        int mGestureChoice = monster.pickGesture();

        // Match player's gesture with that of Monster's.
        // Print Choices
        printGestureDecisions(pGestureChoice, mGestureChoice);

        if (gestureChoices[pGestureChoice] == gestureChoices[mGestureChoice]) return GestureMatchResult.Tie;

        if (gestureChoices[pGestureChoice] == sRock)
        {
            if (gestureChoices[mGestureChoice] == sPaper) return GestureMatchResult.Lost;
            return GestureMatchResult.Won;
        }
        else if (gestureChoices[pGestureChoice] == sPaper)
        {
            if (gestureChoices[mGestureChoice] == sScissors) return GestureMatchResult.Lost;
            return GestureMatchResult.Won;
        }
        else if (gestureChoices[pGestureChoice] == sScissors)
        {
            if (gestureChoices[mGestureChoice] == sRock) return GestureMatchResult.Lost;
            return GestureMatchResult.Won;
        }
        Console.WriteLine("<=============>");

        return GestureMatchResult.Tie;
    }

    void resolveParry()
    {
        cp.WriteLnYellow("You parried the attack.");
        cp.WriteLnWhite("Pick a contingency:");
        int pContChoice = input.showAndPickAnItem(contingencyChoices);

        if (contingencyChoices[pContChoice] == sPunish)
        {
            // TODO: EXPLAIN THE PLAYER WHAT HAPPENED !!
            // Run Dice sequence and do direct damage
            int diceRoll = dice.rollDice();
            if (diceRoll == 1 || diceRoll == 6)
            {
                monster.takeDamage(player.getAttack());
            }
        }
        if (contingencyChoices[pContChoice] == sUseItem)
        {
            // TODO: Implement the logic to buuff stats
            // Show Items and run sequence
            int pItemChoice = input.showAndPickAnItem(itemChoices.Select(o => o.Name).ToList());

            itemChoices[pItemChoice].resolveDidConsume();
        }
    }

    void printGestureDecisions(int pGestureIndex, int mGestureIndex)
    {
        //cp.WriteLnRed("\n\n     ==\r\n     ||_________________________\r\nOOOOO||________________________/\r\n     ||\r\n     ==");
        cp.WriteGreen($"{gestureChoices[pGestureIndex]} {Emoji.X} ");
        cp.PlayRollingSequence(color: null);
        cp.WriteGreen($"{gestureChoices[mGestureIndex]}\n");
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