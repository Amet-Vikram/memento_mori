public class StrengthPotion : Items
{
    int targetRoll;
    int buffValue;

    RNGUtils dice = new RNGUtils();
    ColorPal cp = new ColorPal();
    public StrengthPotion(string name, int rollTarget, int buffValue) 
        : base(name, description: $"Add {buffValue} damage if dice rolls {rollTarget}.", ConsumableType.AtkBuff)
    {
        if (rollTarget > (dice.getDiceMax() * 2))
        {
            throw new Exception("Target cannot be more than 2X Dice Max");
        }
        this.targetRoll = rollTarget;
        this.buffValue = buffValue;
    }

    public override bool isConsumed()
    {
        int rolledNumber = dice.rollTwoDice();

        if (rolledNumber == targetRoll)
        {
            cp.WriteLnGreen($"Attack increased by {buffValue}.");
            return true;
        }
        cp.WriteLnRed("Failed.");
        return false;
    }

    public int getBuffValue() => buffValue;
}