using Auction.Core;
using Auction.Infrastructure;

namespace Auction.UI;




public class RegisterMenu : IMenuOption
{
    public void Run()
    {   
        
        Console.Clear();
        Console.WriteLine("Register new account");
        Console.WriteLine("Enter email: ");
        User user = new();
        user.Email = Console.ReadLine();
        Console.WriteLine("Enter password: ");
        user.Password = Console.ReadLine();
        Console.WriteLine("Enter Name: ");
        user.Name = Console.ReadLine();
        Console.WriteLine("Registering Complete");
        
        //Disabled currently
        //SQL_Execute.RegisterUser(user);

    }


    public override string ToString()
    {
        return "[2] Register";
    }
}