namespace Auction.Core;

class UserPayment
{

    public int Id {get; set;}
    public int UserId {get; set;}

    public int CreditCardNr {get; set;}

    public int CVCNr {get; set;} 

    public int AuctionId {get; set;}

    public bool isPaid {get; set;}

    public decimal? PaymentAmount {get; set;}

    public DateTime PaidDate {get; set;}

}