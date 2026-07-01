namespace baitapbuoi14.bai_3;

public class Airplane : IFly
{
    public int speed;
    public Airplane(int speed)
    {
        this.speed = speed;
    }
    public void Fly()
    {
        this.speed = speed;
        Console.WriteLine($"Airplane fly through sky in {speed} km/h");
    }
}