using System;

class TicketPriceCalculator
{
    static void Main(string[] args)
    {
        Console.WriteLine("Ticket Price Calculator");
        Console.Write("Enter your age: ");
        
        if (int.TryParse(Console.ReadLine(), out int age))
        {
            if (age >= 0)
            {
                decimal ticketPrice = (age <= 12 || age >= 65) ? 7.00m : 10.00m;
                Console.WriteLine($"Ticket Price: GHC{ticketPrice:F2}");
            }
            else
            {
                Console.WriteLine("Error: Age cannot be negative.");
            }
        }
        else
        {
            Console.WriteLine("Error: Please enter a valid number.");
        }
        
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}