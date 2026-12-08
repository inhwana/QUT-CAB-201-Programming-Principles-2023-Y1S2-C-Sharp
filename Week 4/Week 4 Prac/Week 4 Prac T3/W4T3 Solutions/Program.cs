using System;
using System.Collections.Generic;
using static System.Console;

namespace MedianTemperature
{
    public class Program
    {
        const string
            PROMPT = "Please enter a temperature reading, or {0} to finish:",
            EMPTY_LIST = "Median is not defined for an empty list.",
            SENTINEL = "99999999",
            MEDIAN_FORMAT = "The median is {0:f2} degrees."
            ;

        static void Main(string[] args)
        {
            // Keep the following line intact 
            Console.WriteLine("===========================");

            List<double> temperatures = new List<double>();

            while (true)
            {
                WriteLine(PROMPT, SENTINEL);
                string userInput = ReadLine();

                if (userInput.Trim() == SENTINEL)
                {
                    break;
                }

                double temp = double.Parse(userInput);
                temperatures.Add(temp);
            }

            if (temperatures.Count == 0)
            {
                WriteLine(EMPTY_LIST);
            }
            else
            {
                temperatures.Sort();

                int n = temperatures.Count;
                List<double> x = temperatures;
                double median;

                if (n % 2 != 0)
                {
                    median = x[n / 2];
                }
                else
                {
                    median = (x[n / 2] + x[n / 2 - 1]) / 2;
                }

                WriteLine(MEDIAN_FORMAT, median);
            }

            // Keep the following line intact
            Console.WriteLine("===========================");
        }
    }
}