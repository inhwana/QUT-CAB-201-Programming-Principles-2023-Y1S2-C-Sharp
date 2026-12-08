namespace PHIndicator;
class Program
{
    static void Main(string[] args)
    {
        // Keep the following line intact
        Console.WriteLine("===========================");
        IPHIndicator litmus, turmeric, universal;

        // Insert your solution here.
        // Prompt user for pH value (a double) using the following message:
        // "Enter the pH value of your solution:"
        Console.WriteLine("Enter the pH value of your solution:");

        // If the user enters anything that cannot be parsed to a double,
        // print "Invalid input." and prompt again.
        double ph;
        while (!double.TryParse(Console.ReadLine(), out ph))
        {
            Console.WriteLine("Invalid input.");
        }

        // Create an instance of Litmus, Turmeric and UniversalIndicator.
        litmus = new Litmus();
        turmeric = new Turmeric();
        universal = new UniversalIndicator();

        // Set the pH value of the three instances to the user input.
        litmus.SetPH(ph);
        turmeric.SetPH(ph);
        universal.SetPH(ph);

        // Print the color of the three instances using the following message:
        // "The litmus paper turns {color} under this pH."
        // "The turmeric solution turns {color} under this pH."
        // "The universal indicator turns {color} under this pH."
        Console.WriteLine($"The litmus paper turns {litmus.GetColor()} under this pH.");
        Console.WriteLine($"The turmeric solution turns {turmeric.GetColor()} under this pH.");
        Console.WriteLine($"The universal indicator turns {universal.GetColor()} under this pH.");

        // Keep the following line intact
        Console.WriteLine("===========================");
    }
}