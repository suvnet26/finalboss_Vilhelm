namespace Auction.Core;

public interface IUserRepository
{
    User GetUserId(int id);
}