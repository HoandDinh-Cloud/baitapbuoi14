namespace baitapbuoi14;

public class Fish: Animal, ISwim
{
    public Fish(string Name) : base(Name)
    {
    }

    public override void Sound()
    {
        Console.WriteLine("Bluf Bluf");
    }

    public void Swim()
    {
        Console.WriteLine($"{Name} is Swimming");
    }
}