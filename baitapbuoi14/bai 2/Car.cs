namespace baitapbuoi14.bai_2;

public class Car: Vehicle
{
    public Car(string Brand, int Speed) : base(Brand, Speed)
    {
        
    }

    public override void Move()
    {
        Console.WriteLine($"{Brand} moves on Street in {Speed} km/h");
    }
}