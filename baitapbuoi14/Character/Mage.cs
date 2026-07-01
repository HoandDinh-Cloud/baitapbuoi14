namespace baitapbuoi14.Character;

public class Mage : Character
{
    public Mage(string Name, int HP) : base(Name, HP)
    {
    }

    public override void Attack()
    {
        Console.WriteLine($"{Name} using Fire Ball");
        Console.WriteLine($"Enemy -50 HP");
    }
}