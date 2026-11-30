namespace Auction.Core;


class Bid
{
    public int BidderId {get; set;}
    public int AuctionId {get; set;}
    public decimal BidAmount {get; set;}
    public DateTime BidDate {get; set;}

}