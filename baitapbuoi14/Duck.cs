namespace baitapbuoi14;

public class Duck: Animal
{
    public Duck(string Name) : base(Name)
    {
        this.Name = Name;
    }
    public override void Sound()
    {
        Console.WriteLine("Wack Wack");
    }
}