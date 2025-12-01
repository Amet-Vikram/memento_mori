using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Monster : Entity
{
    RNGUtils rng = new RNGUtils();

    //int mHealthMax = 101, mHealthMin = 50;
    //int mAttackMax = 11, mAttackMin = 5;
    public Monster(string Name)
    {
        this.Name = Name;
        setHealth(100);
        setAttack(5);
    }

    public string Name { get; set; }

    public string getMonsterStats()
    {
        return $"\nName: {this.Name}\nHealth: {getHealth()}\nAttack: {getAttack()}";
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
}

