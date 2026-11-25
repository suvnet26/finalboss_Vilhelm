namespace Auction.Core;

public interface IAccountRepository
{
    Account GetAccountId(int id);
}