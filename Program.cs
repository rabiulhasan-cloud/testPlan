using System;

namespace EasyCarProgram
{
    // -------------------------
    // PARENT CLASS
    // -------------------------
    class Car
    {
        // Stores the car model
        public string Model;

        // Stores the car year
        public int Year;

        // Virtual method so it can be overridden
        public virtual void ShowDetails()
        {
            Console.WriteLine("Car Model: " + Model);
            Console.WriteLine("Car Year: " + Year);
        }
    }

    // -------------------------
    // CHILD CLASS
    // -------------------------
    // CarDetails inherits from Car
    class CarDetails : Car
    {
        // Stores the car colour
        public string Colour;

        // Override the parent method
        public override void ShowDetails()
        {
            Console.WriteLine("Car Model: " + Model);
            Console.WriteLine("Car Year: " + Year);
            Console.WriteLine("Car Colour: " + Colour);
        }
    }

    // -------------------------
    // MAIN PROGRAM
    // -------------------------
    class Program
    {
        static void Main(string[] args)
        {
            // Create object from child class
            CarDetails myCar = new CarDetails();

            // Ask user for input
            Console.Write("Enter car model: ");
            myCar.Model = Console.ReadLine();

            Console.Write("Enter car year: ");
            myCar.Year = int.Parse(Console.ReadLine());

            Console.Write("Enter car colour: ");
            myCar.Colour = Console.ReadLine();

            Console.WriteLine();

            // Call overridden method
            myCar.ShowDetails();

            // Keep console open
            Console.ReadLine();
        }
    }
}
