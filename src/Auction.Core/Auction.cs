namespace Auction.Core;

class Auction
{
    int Id {get; set;}
    decimal BuyoutPrice {get; set;}
    decimal MinimumBid {get; set;}
    decimal CurrentHighestBid {get; set;}
    DateTime StartDate {get; set;}
    DateTime EndDate {get; set;}
    int CategoryId {get; set;}
    int BrandId {get; set;}
    int StatusId {get; set;}

}