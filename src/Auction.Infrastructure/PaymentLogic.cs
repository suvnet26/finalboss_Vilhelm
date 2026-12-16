using Auction.Core;
namespace Auction.Infrastructure;


class Payment
{
    public static void PayAuction(UserPayment uP)
    {
        uP.PaidDate = DateTime.Now;
        uP.isPaid = true;
        //Registrear betalningen i systemet
        SQL_Execute.PayForAuction(uP);
        SQL_Execute.SetAuctionStatus(3, uP);

    }
}