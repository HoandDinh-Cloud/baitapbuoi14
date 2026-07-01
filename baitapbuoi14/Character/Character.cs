namespace baitapbuoi14.Character;

public abstract class Character
{
    protected string Name;
    protected int HP;
    
    public  Character(string Name, int HP)
    {
        this.Name = Name;
        this.HP = HP;
    }

    public abstract void Attack();
    
    public void Move()
    {
        Console.WriteLine($"{Name} is moving");
    }
    
    
}