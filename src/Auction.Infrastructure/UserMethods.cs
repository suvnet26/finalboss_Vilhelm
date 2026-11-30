namespace Auction.Infrastructure;
using Auction.Core;

class UserMethods
{
    public static void ShowActiveAuctions()
    {
        Console.WriteLine("Not implemented yet. Returning to User Menu");

    }

    public static void CreateAuction()
    {
        Console.Clear();
        Console.WriteLine("\n---Create Auction---");
        Auction auction = new();
        Console.WriteLine("Enter Auction Item Name: ");
        string input = Console.ReadLine();
        auction.Name = input;
        
        decimal Price;
        Console.WriteLine("Start price: ");
        while(!decimal.TryParse(Console.ReadLine(), out Price))
        {
            Console.WriteLine("Invalid Price");
        }
        auction.StartPrice = Price;


        DateTime date;
        Console.WriteLine("Enter Start Date (yyyy-mm-dd): ");
        while(!DateTime.TryParse(Console.ReadLine(), out date))
        {
            Console.WriteLine("Invalid date, try again (yyyy-mm-dd): ");
        }
        auction.StartDate = date;
        
        Console.WriteLine("How many days should the Auction go on for?: ");
        int days;
        while(!int.TryParse(Console.ReadLine(), out days))
        {
            Console.WriteLine("Invalid amount of days");
        }
        
        auction.EndDate = date.AddDays(days);

    }
}