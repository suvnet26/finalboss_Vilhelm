namespace Auction.Core;


class Bid
{
    public int BidderId {get; set;}
    public int AuctionId {get; set;}
    public decimal BidAmount {get; set;}
    public DateTime BidDate {get; set;}

    //Inte i databasen
    public bool IsOutbid { get; set; }


    //Inte i samma table
    public string AuctionName {get; set;} 

}