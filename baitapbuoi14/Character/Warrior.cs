namespace baitapbuoi14.Character;

public class Warrior: Character
{
    public Warrior(string Name, int HP) : base(Name, HP)
    {
    }

    public override void Attack()
    {
        Console.WriteLine($"{Name} using sword attacking");
        Console.WriteLine($"Enemy -30 HP");
    }
}