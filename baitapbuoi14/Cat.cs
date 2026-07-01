namespace baitapbuoi14;

public class Cat: Animal
{
    public Cat(string Name) : base(Name)
    {
        this.Name = Name;
    }
    public override void Sound()
    {
        Console.WriteLine("Meow Meow");
    }
}