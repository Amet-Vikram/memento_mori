using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

public class Monster : Entity
{
    RNGUtils rng = new RNGUtils();
    int id;
    List<string?> monsterDrops = new List<string?>();
    public Monster() { }

    public Monster(int id)
    {
        this.id = id;
    }

    [JsonInclude]
    public int Health
    {
        get { return getHealth(); }
        set { setHealth(value); }
    }

    [JsonInclude]
    public int Attack
    {
        get { return getAttack(); }
        set { setAttack(value); }
    }

    [JsonInclude]
    public string Name { get; set; }

    [JsonInclude]
    public List<string?> MonsterDrops
    {
        get { return monsterDrops; }
        set { monsterDrops = value; }
    }

    [JsonInclude]
    public int Id
    {
        get { return id; }
        set { id = value; }
    }

    public string getMonsterStats()
    {
        return $"\n\tName: {this.Name}\n\tHealth: {getHealth()}\n\tAttack: {getAttack()}";
    }

    public int pickGesture()
    {
        return rng.generateRNG(Min: 0, Max: 2);
    }

    public void takeDamage(int damage)
    {
        if ((getHealth() - damage) < 0)
        {
            setHealth(0);
            return;
        }
        setHealth(getHealth() - damage);
    }

    public string? salvage()
    {
        int randomIndex = rng.generateRNG(Min: 0, Max: monsterDrops.Count - 1);
        return monsterDrops[randomIndex];
    }
}

