using System;
using System.Collections.Generic;

namespace CommissionList
{
    public class Program
    {
        static void Main()
        {
            // Keep the following line intact 
            Console.WriteLine("===========================");

            // Insert your solution here.
            const string prompt = "Sale value:";
            List<int> sales = new List<int>();
            List<decimal> commissions = new List<decimal>();

            Console.WriteLine("Number of sales:");
            int number = int.Parse(Console.ReadLine());

            for (int i = 0; i < number; i++)
            {
                Console.WriteLine(prompt);
                int sale = int.Parse(Console.ReadLine());
                sales.Add(sale);
            }

            decimal commission = 0;
            foreach (int sale in sales)
            {
                if (sale > -1 && sale <= 15000)
                {
                    commission = sale * 0.05M;
                }
                else if (sale > 15000 && sale <= 24000)
                {
                    commission = sale * 0.07M;
                }
                else if (sale > 24000)
                {
                    commission = sale * 0.10M;
                }
                commissions.Add(commission);
            }

            // Output
            Console.WriteLine("---------------------------");
            Console.WriteLine("Your commissions:");

            for (int z = 0; z < commissions.Count(); z++)
            {
                Console.WriteLine($"Commission on sale {sales[z].ToString("C")} = {commissions[z].ToString("C")}");
            }

            string totalCommission = commissions.Sum().ToString("C");
            Console.WriteLine($"Total commission = {totalCommission}");

            // Keep the following line intact
            Console.WriteLine("===========================");
        }
    }
}