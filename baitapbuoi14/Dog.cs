namespace baitapbuoi14;

public class Dog: Animal
{
    public Dog(string Name) : base(Name)
    {
        this.Name = Name;
    }
    public override void Sound()
    {
        Console.WriteLine("Woof Woof");
    }
}