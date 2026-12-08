using System;
using static System.Console;

namespace CsvParse
{
    public class Program
    {
        const string
            PROMPT = "Please enter a list of integer values separated by commas:",
            EMPTY_LIST = "The supplied list is empty.",
            H_RULE = "---------------------------",
            ITEM_FORMAT = "The square of {0} is {1}.";
        const char DELIMITER = ',';

        static void Main()
        {
            // Keep the following line intact 
            Console.WriteLine("===========================");

            WriteLine(PROMPT);
            string userInput = ReadLine().Trim();

            WriteLine(H_RULE);

            if (userInput.Length == 0)
            {
                WriteLine(EMPTY_LIST);
            }
            else
            {
                string[] parts = userInput.Split(DELIMITER);
                int[] values = new int[parts.Length];

                for (int i = 0; i < parts.Length; i++)
                {
                    values[i] = int.Parse(parts[i]);
                }

                for (int i = 0; i < values.Length; i++)
                {
                    int val = values[i];
                    WriteLine(ITEM_FORMAT, val, val * val);
                }
            }

            // Keep the following line intact
            Console.WriteLine("===========================");
        }
    }
}