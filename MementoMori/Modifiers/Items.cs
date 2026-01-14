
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

    public Items(string name, string description)
    {
        Name = name;
        Description = description;
    }

    // Condition to be met for this Item to be consumed.
    public abstract bool resolveUsage();
}