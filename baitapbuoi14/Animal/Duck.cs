using baitapbuoi14.bai_3;

namespace baitapbuoi14;

public class Duck: Animal, ISwim, IFly
{
    public Duck(string Name) : base(Name)
    {
        this.Name = Name;
    }
    public override void Sound()
    {
        Console.WriteLine("Wack Wack");
    }

    public void Swim()
    {
        Console.WriteLine($"{Name} is Swimming");
    }

    public void Fly()
    {
        Console.WriteLine($"{Name} is Flying");
    }
}