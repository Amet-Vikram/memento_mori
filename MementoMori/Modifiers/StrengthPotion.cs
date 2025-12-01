public class StrengthPotion : Items
{
    int targetRoll;
    int buffValue;

    RNGUtils dice = new RNGUtils();
    ColorPal cp = new ColorPal();
    ConsumableType type = ConsumableType.AtkBuff;
    public StrengthPotion(string name, string description, int rollTarget, int buffValue) : base(name, description)
    {
        if (rollTarget > (dice.getDiceMax() * 2))
        {
            throw new Exception("Target cannot be more than 2X Dice Max");
        }
        this.targetRoll = rollTarget;
        this.buffValue = buffValue;
    }

    public override bool resolveDidConsume()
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