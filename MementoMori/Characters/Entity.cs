
using System.Text.Json.Serialization;

public class Entity
{
    int health;
    int attack;

    [JsonInclude]
    public int Health { get { return health; } set { health = value; } }
    [JsonInclude]
    public int Attack { get { return attack; } set { attack = value; } }

    public int getHealth() { return health; }
    public void setHealth(int newHealth) { this.health = newHealth; }

    public int getAttack() { return attack; }
    public void setAttack(int newAttack) { this.attack = newAttack; }
}
