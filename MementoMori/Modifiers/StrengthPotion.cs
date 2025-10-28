public class StrengthPotion : Items
{
    int targetRoll;
    int buffValue;

    RNGUtils dice = new RNGUtils();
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

    public override bool consume()
    {
        int rolledNumber = dice.rollTwoDice();

        if (rolledNumber == targetRoll)
        {
            return true;
        }
        return false;
    }

    public int getBuffValue() => buffValue;
}