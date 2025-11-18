public class Boat : Vehicle
{
    public Boat(string name) : base(name){}

    public override void Drive()
    {
        Console.WriteLine($"The {_name} glides across the water!");
    }

    public override void Refule()
    {
        Console.WriteLine($"The {_name} stops at the port to refule!");
    }
}