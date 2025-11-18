using System.Runtime.InteropServices;
using Microsoft.VisualBasic;

namespace cse210_unit05_ta;

class Program
{
    static void Main(string[] args)
    {
        Vehicle car = new Car("Ford");
        // car.Drive();

        // TODO: Instantiate a Boat, an Airplane, and a Motorcycle
        Vehicle boat = new Boat("Speed Boat");
        // boat.Drive();

        Vehicle motorcycle = new Motorcycle("Harley");
        // motorcycle.Drive();

        Vehicle airplane = new Airplane("Boeing 747");
        // airplane.Drive();
        // TODO: Create a list to hold multiple vehicles and call .Drive() on each one
         var lst = new List<Vehicle> {car , boat , motorcycle , airplane};

         foreach(Vehicle v in lst)
        {
            v.Drive();  
            v.Refule();       
        }
    }
}
