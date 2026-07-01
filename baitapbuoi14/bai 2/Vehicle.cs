namespace baitapbuoi14.bai_2;

public abstract class Vehicle
{
    protected string Brand;
    protected int Speed;
   
    public  Vehicle(string Brand, int Speed)
    {
        this.Brand = Brand;
        this.Speed = Speed;
    }

    public void Start()
    {
        Console.WriteLine($"{Brand} is starting...");
        Console.WriteLine($"{Speed} km/h");
    }
    public void Stop()
    {
        Console.WriteLine($"{Brand} is stopping...");
    }
    public abstract void Move();
}