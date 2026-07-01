namespace baitapbuoi14.bai_2;

public class Bike : Vehicle
{
    public Bike(string Brand, int Speed) : base(Brand, Speed)
    {
        
    }

    public override void Move()
    {
        Console.WriteLine($"{Brand} moves on road with {Speed} km/h");
    }
}