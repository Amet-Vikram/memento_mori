
public class HealthFlask : Items
{
    int targetRoll;
    int buffValue;
    RNGUtils dice = new RNGUtils();
    ConsumableType type = ConsumableType.HealthBuff;

    public HealthFlask(string name, string description, int rollTarget, int buffValue) : base(name, description)
    {
        if (rollTarget > dice.getDiceMax())
        {
            throw new Exception("Target cannot be more than Dice Max");
        }
        this.targetRoll = rollTarget;
        this.buffValue = buffValue;
    }

    public override bool consume()
    {
        int rolledNumber = dice.rollDice();

        if (rolledNumber >= targetRoll)
        {
            return true;
        }
        return false;
    }

    public int getBuffValue() => buffValue;
}