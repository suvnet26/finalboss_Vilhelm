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
        
        
        while(true)
        {
        string input = Console.ReadLine() ?? "";
        if(input == "0") return;
        if(input.Contains("@"))
            {
            user.Email = input;
              break;  
            } 
        Console.WriteLine("Invalid email try again");
        
        }



        Console.WriteLine("Enter password: ");
        user.Password = Console.ReadLine();
        Console.WriteLine("Enter Name: ");
        user.Name = Console.ReadLine();
        Console.WriteLine("Registering Complete");
        
        //TODO Disabled currently
        SQL_Execute.RegisterUser(user);

    }


    public override string ToString()
    {
        return "[2] Register";
    }
}