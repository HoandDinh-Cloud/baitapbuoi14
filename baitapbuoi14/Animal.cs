namespace baitapbuoi14;

public abstract class Animal
{
    protected string Name;

    public Animal(string Name)
    {
        this.Name = Name;
    }
    public void Eat()
    {
        Console.WriteLine($"{Name} is eating");
    }

    public abstract void Sound();
}