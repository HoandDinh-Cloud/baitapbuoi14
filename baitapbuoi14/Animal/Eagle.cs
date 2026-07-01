using baitapbuoi14.bai_3;

namespace baitapbuoi14;

public class Eagle: Animal, IFly
{
    public Eagle(string Name) : base(Name)
    {
    }

    public override void Sound()
    {
        Console.WriteLine("Arrg Arrg");
    }

    public void Fly()
    {
        Console.WriteLine($"{Name} is Flying fast");
    }
}