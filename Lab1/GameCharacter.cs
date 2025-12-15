using System;

public class GameCharacter
{
    public string Name;
    public int Level;
    public int Health;
    public CharacterClass CharacterClass;

    private bool IsAlive => Health > 0;

    public void Attack()
    {
        Console.WriteLine($"{Name} атакує як {CharacterClass}!");
    }

    public void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health < 0)
            Health = 0;
    }

    public void Heal(int amount)
    {
        Health += amount;
        if (Health > 100)
            Health = 100;
    }

    public void LevelUp()
    {
        if (Level < 100)
            Level++;
    }

    public string GetInfo()
    {
        return $"{Name,-12} | {CharacterClass,-8} | {Level,3} | {Health,3} | {(IsAlive ? "Alive" : "Dead")}";
    }
}

