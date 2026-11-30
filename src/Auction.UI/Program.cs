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

        Console.Write("Val: ");
        var input = int.Parse(Console.ReadLine());

        options[input-1].Run();   
        }       
    }
}