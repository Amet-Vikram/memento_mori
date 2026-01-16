
public class HealthFlask : Items
{
    int targetRoll;
    int buffValue;
    RNGUtils dice = new RNGUtils();
    ColorPal cp = new ColorPal();

    public HealthFlask(string name, int rollTarget, int buffValue) 
        : base(name, description: $"Heal {buffValue} if dice rolls larger than {rollTarget}", ConsumableType.HealthBuff)
    {
        if (rollTarget > dice.getDiceMax())
        {
            throw new Exception("Target cannot be more than Dice Max");
        }
        this.targetRoll = rollTarget;
        this.buffValue = buffValue;
    }

    public override bool isConsumed()
    {
        int rolledNumber = dice.rollDice();

        if (rolledNumber >= targetRoll)
        {
            cp.WriteLnGreen($"You healed {buffValue}.");
            return true;
        }
        cp.WriteLnRed("Failed to heal.");
        return false;
    }

    public int getBuffValue() => buffValue;
}