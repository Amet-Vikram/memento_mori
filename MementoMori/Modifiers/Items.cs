
using System.Text.Json.Serialization;

public enum ConsumableType 
{
    HealthBuff,
    AtkBuff
}
public abstract class Items
{
    // Name of the item
    public string Name { get; set; }
    // Description of the item
    public string Description { get; set; }
    public ConsumableType Type { get; set; }

    public Items(string name, string description, ConsumableType type)
    {
        Name = name;
        Description = description;
        Type = type;
    }

    // Condition to be met for this Item to be consumed.
    public abstract bool isConsumed();
}