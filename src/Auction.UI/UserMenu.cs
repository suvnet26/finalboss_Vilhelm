using Auction.Core;

namespace Auction.UI;




public class UserMenu : IMenuOption
{
    User User;

    public UserMenu(User user)
    {
        User = user;
    }

    public void Run()
    {
        throw new NotImplementedException();
    }


    public override string ToString()
    {
        return "[1] User Menu";
    }
}