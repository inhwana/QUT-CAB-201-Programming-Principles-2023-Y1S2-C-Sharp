namespace DirectionalInputs;
class Program
{
    static void Main(string[] args)
    {
        // Keep the following lines intact 
        Console.WriteLine("===========================");
        int x = 0, y = 0;
        int distance;
        Console.WriteLine("Enter a path consisting of N, S, E, W: ");
        string path = Console.ReadLine();

        // Insert your solution here
        // Loop through each character in the path
        for (int i = 0; i < path.Length; i++)
        {
            // Call the TryParse method for the current character, providing the character and using out parameters to get the change in position (xDiff, yDiff)
            // If the TryParse method returns true, update the current position (x and y) by adding xDiff to x and yDiff to y
            if (Direction.TryParse(path[i], out int xDiff, out int yDiff))
            {
                x += xDiff;
                y += yDiff;
            }
            // If the TryParse method returns false, display the message "Could not parse a character."
            else
            {
                Console.WriteLine("Could not parse a character.");
            }
        }
        // Calculate the Manhattan distance from the into the variable called distance
        distance = Math.Abs(x) + Math.Abs(y);

        // Keep the following lines intact
        Console.WriteLine($"The Manhattan distance from the origin is {distance}.");
        Console.WriteLine("===========================");
    }
}