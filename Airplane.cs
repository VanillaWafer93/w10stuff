public class Airplane : Vehicle
{
    public Airplane(string name) : base(name){}

    public override void Drive()
    {
        Console.WriteLine($"The {_name} flies through the sky!");
    }

    public override void Refule()
    {
        Console.WriteLine($"The {_name} attaches to a line and gets fuel mid-air!");   
    }
}