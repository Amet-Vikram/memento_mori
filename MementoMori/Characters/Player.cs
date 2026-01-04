using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Player : Entity
{
    RNGUtils rng = new RNGUtils();

    int MAX_PLAYER_TOT_HEALTH = 120;

    int pHealthMax = 101, pHealthMin = 50;
    int pAttackMax = 11, pAttackMin = 5;
    public Player(string Name)
    {
        this.Name = Name;
        setHealth(rng.generateRNG(pHealthMax, pHealthMin));
        setAttack(rng.generateRNG(pAttackMax, pAttackMin));
    }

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
}

