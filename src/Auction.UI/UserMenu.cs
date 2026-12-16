using Auction.Core;
using Auction.Infrastructure;

namespace Auction.UI;




public class UserMenu : IMenuOption
{
    User User;

    public UserMenu(User user)
    {
        User = user;

        
        
        User.id = SQL_Query.GetUserIdFromEmail(User.Email);
        User.Name = SQL_Query.GetUserNameFromId(User.id);
    }

    public void Run()
    {
        while (true)
        {
            Console.Clear();

            Console.WriteLine($"\nWelcome {User.Name}");
            Console.WriteLine("---User Menu---");
            Console.WriteLine("[1] Show Active Auctions");
            Console.WriteLine("[2] Show My Auctions");
            Console.WriteLine("[3] Show My Bids");
            Console.WriteLine("[4] Show Watchlist");
            Console.WriteLine("[5] Create Auction");
            Console.WriteLine("[6] Show won auctions");
            Console.WriteLine("[7] Logout");

            Console.Write("Choice: ");
            
            var input = int.Parse(Console.ReadLine());
            
            switch (input)
            {
                case 1:
                    
                    UserMethods.ShowActiveAuctions(User);                    
                    break;      

                case 2:
                    
                    UserMethods.ShowUserListedAuctions(User);
                    break;
                case 3:
                    UserMethods.ShowUserBids(User);
                    break;
                case 4:
                    UserMethods.ShowWatchlist(User);
                break;

                case 5:

                    UserMethods.CreateAuction(User);
                
                break;

                case 6:
                    
                    UserMethods.ShowWonAuctions(User);

                    return;     
                case 7:
                Console.WriteLine("Logging out");
                return;
            }
        }
    }


    
}