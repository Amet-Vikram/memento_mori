using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Player : Entity
{
    RNGUtils rng = new RNGUtils();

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
        return $"\nName: {this.Name}\nHealth: {getHealth()}\nAttack: {getAttack()}";
    }


}

