namespace Auction.Core;

public class Auctionh
{
    public int Id {get; set;}

    public int SellerId {get; set;}
    public DateTime StartDate {get; set;}
    public DateTime EndDate {get; set;}
    public decimal StartPrice {get; set;}
    public string? Name {get; set;}
    public int StatusId {get; set;}

    //Inte i tablen
    public decimal? HighestBid {get; set;}

    //Status: 1 = Active, 2 = Hidden, 3 = Completed 
}