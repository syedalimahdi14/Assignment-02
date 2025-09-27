// See https://aka.ms/new-console-template for more information
using System;

class Program
{
    static void Main()
    {
        // Step 1: Read and validate N
        int N;
        while (true)
        {
            Console.Write("Enter number of temperature readings (N > 0): ");
            string? input = Console.ReadLine()?.Trim();

            if (int.TryParse(input, out N) && N > 0)
                break;
            else
                Console.WriteLine("Invalid input! Please enter a positive integer.");
        }

        // Step 2: Create array
        int[] temps = new int[N];

        // Step 3: Read temperatures
        for (int  i = N - 1; i >= 0; i--)
        {
            while (true)
            {
                Console.Write("Enter temperature reading");

            }
        }
    }
}