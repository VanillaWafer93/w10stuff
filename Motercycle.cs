public class Motorcycle : Vehicle
{
    public Motorcycle(string name) : base(name){}

    public override void Drive()
    {
        Console.WriteLine($"The {_name} weaves between lanes!");
    }

    public override void Refule()
    {
        Console.WriteLine($"The {_name} rider takes his helmet and gloves off to refuel");
    }
}