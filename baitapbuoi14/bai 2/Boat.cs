namespace baitapbuoi14.bai_2;

public class Boat: Vehicle
{
    public Boat(string Brand, int Speed) : base(Brand, Speed)
    {
        
    }

    public override void Move()
    {
        Console.WriteLine($"{Brand} moves on water in {Speed} km/h");
    }
}