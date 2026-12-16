namespace Auction.UI;

using Auction.Core;
using Auction.Infrastructure;

public class Program
{

    static void Main()
    {
        Console.WriteLine("WELCOME TO AUKTION");
        Console.WriteLine("----------------------");

        IMenuOption[] options =
                        [new LogInMenu(),
                        new RegisterMenu()];

        while(true)
        {
        

        foreach (var item in options)
        {
        Console.WriteLine(item);
        }

        Console.Write("Choice: ");
        int choice;

        while(true)
        {
        var input = Console.ReadLine();
        if(int.TryParse(input, out choice)) break;
        Console.WriteLine("Invalid input, try again");

        }

        options[choice-1].Run();   
        }       
    }
}