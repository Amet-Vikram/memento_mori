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
        this.Name = name + " " + resolvePlayerTitle();
    }

    [JsonInclude]
    public string Name { get; set; }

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
