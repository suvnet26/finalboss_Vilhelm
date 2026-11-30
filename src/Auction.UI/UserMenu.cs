using Auction.Core;
using Auction.Infrastructure;

namespace Auction.UI;




public class UserMenu : IMenuOption
{
    User User;

    public UserMenu(User user)
    {
        User = user;
        
        //User.id = SQL_Query.GetUserIdFromEmail(User.Email);
        //User.Name = SQL_Query.GetUserNameFromId(User.id);
    }

    public void Run()
    {   
        Console.Clear();

        Console.WriteLine("\n---User Menu---");
        Console.WriteLine("[1] Show Active Auctions");
        Console.WriteLine("[2] Show My Auctions");
        Console.WriteLine("[3] Show My Bids");
        Console.WriteLine("[4] Show Watchlist");
        Console.WriteLine("[5] Create Auction");


        Console.Write("Val: ");
        var input = int.Parse(Console.ReadLine());

        switch(input)
        {
            case 1:
            break;
            case 2:
            break;
        }
    }


    
}