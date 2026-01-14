using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

public class Player : Entity
{
    RNGUtils rng = new RNGUtils();

    int MAX_PLAYER_TOT_HEALTH = 120;

    int pHealthMax = 100, pHealthMin = 40;
    int pAttackMax = 11, pAttackMin = 5;

    public Player() { }

    public Player(string name)
    {
        setHealth(rng.generateRNG(pHealthMax, pHealthMin));
        setAttack(rng.generateRNG(pAttackMax, pAttackMin));
        Name = name + " " + resolvePlayerTitle();
        HeldItems = [];
        HasDagger = false;
        HasShield = false;
    }

    [JsonInclude]
    public string Name { get; set; }

    [JsonInclude]
    public bool HasShield { get; set; }

    [JsonInclude]
    public bool HasDagger { get; set; }

    [JsonInclude]
    public Dictionary<String, int> HeldItems{ get; set; }

    public string getPlayerStats()
    {
        return $"\n\tName: {this.Name}\n\tHealth: {getHealth()}\n\tAttack: {getAttack()}";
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

    public void addDamage(int damage)
    {
        setAttack(getAttack() + damage);
    }

    public void addHealth(int health)
    {
        if ((getHealth() + health) >= MAX_PLAYER_TOT_HEALTH)
        {
            setHealth(MAX_PLAYER_TOT_HEALTH);
            return;
        }
        setHealth(getHealth() + health);
    }

    public void addToInventory(String itemName)
    {
        if (HeldItems.ContainsKey(itemName))
        {
            HeldItems[itemName] += 1;
        }
        else
        {
            HeldItems[itemName] = 1;
        }
    }

    public bool removeFromInventory(string itemName, int quantity = 1)
    {
        if (!HeldItems.ContainsKey(itemName))
        {
            return false;
        }

        if (HeldItems[itemName] < quantity)
        {
            return false;
        }

        HeldItems[itemName] -= quantity;

        if (HeldItems[itemName] == 0)
        {
            HeldItems.Remove(itemName);
        }

        return true;
    }

    string resolvePlayerTitle()
    {
        int rangeHealth = pHealthMax - pHealthMin;
        int thirdOfHealth = rangeHealth / 3;
        int rangeAtk = pAttackMax - pAttackMin;
        int thirdOfAtk = rangeAtk / 3;

        int pHealth = getHealth();
        int pAtk = getAttack();

        if (pHealth > (2 * thirdOfHealth + pHealthMin) && pAtk > (2 * thirdOfAtk + pAttackMin))
        {
            return "The Enforcer";
        }
        else if (pHealth > (2 * thirdOfHealth + pHealthMin))
        {
            return "The Gaurdian";
        }
        else if (pAtk > (2 * thirdOfAtk + pAttackMin))
        {
            return "The Trauma Survivor";
        }
        else if (pHealth < (thirdOfHealth + pHealthMin) && pAtk < (thirdOfAtk + pAttackMin))
        {
            return "The Distraction";
        }
        else
        {
            return "The Investigator";
        }
    }
}

// Class : The Trauma Survivor (ATK HIGH, HEALTH: MID)
// Class : The Enforcer (ATK HIGH, HEALTH: HIGH)
// Class : The Gaurdian (ATK MID, HEALTH: HIGH)
// Class : The Distraction (ATK Low, HEALTH: Low)
// Class : The Investigator (Default)
