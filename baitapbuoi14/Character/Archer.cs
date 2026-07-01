namespace baitapbuoi14.Character;

public class Archer: Character
{
    public Archer(string Name, int HP) : base(Name, HP)
    {
    }

    public override void Attack()
    {
        Console.WriteLine($"{Name} shooting 3 arrow ");
        Console.WriteLine($"Enemy -10 HP");
        Console.WriteLine($"Enemy -10 HP");
        Console.WriteLine($"Enemy -10 HP");
    }
}