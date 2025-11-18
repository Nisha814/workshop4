using System;

namespace DemoApp
{
    // Enum for DayType
    enum DayType
    {
        Weekday,
        Weekend
    }

    // Record for Book
    public record Book(string Title, string Author, double Price);

    class Program
    {
        static void Main(string[] args)
        {
            // Part 1: Ask user for a day
            Console.Write("Enter a day (Example: Sunday): ");
            string inputDay = Console.ReadLine()?.Trim();

            DayType dayType;

            // Check if the day is Friday or Saturday
            if (inputDay.Equals("Friday", StringComparison.OrdinalIgnoreCase) ||
                inputDay.Equals("Saturday", StringComparison.OrdinalIgnoreCase))
            {
                dayType = DayType.Weekend;
            }
            else
            {
                dayType = DayType.Weekday;
            }

            Console.WriteLine($"It is: {dayType}");

            // Part 2: Create Book objects
            Book firstBook = new Book("The Alchemist", "Paulo Coelho", 15.99);
            Book secondBook = firstBook with { Title = "The Pilgrimage", Price = 12.99 };

            // Print the first book object
            Console.WriteLine("\nFirst Book details:");
            Console.WriteLine(firstBook);
        }
    }
}

