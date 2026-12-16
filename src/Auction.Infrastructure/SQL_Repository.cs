using Auction.Core;
using Dapper;

namespace Auction.Infrastructure;


class SQL_Execute
{
    public static void RegisterUser(User user)
    {
        using var db = Database.Create();

        db.Execute("insert into User(Email, Password, Name) " +
        "values(@Email, @Password, @Name)"
        , new {Email = user.Email, Password = user.Password, Name = user.Name});

    }

    public static void CreateAuction(Auctionh auction)
    {
        using var db = Database.Create();

        db.Execute("insert into Auction(SellerId, StartDate, EndDate, StartPrice, Name, StatusId)"+ 
        "values(@SellerId, @StartDate, @EndDate, @StartPrice, @Name,@StatusId)",
        new {SellerId = auction.SellerId, StartDate = auction.StartDate, EndDate = auction.EndDate, Name = auction.Name, StatusId = auction.StatusId, StartPrice = auction.StartPrice});
    }

    public static void PlaceBid(Bid bid)
    {
        using var db = Database.Create();

        db.Execute("insert into Bid(BidderId, AuctionId, BidAmount, BidDate)" +
        "values(@BidderId, @AuctionId,@BidAmount, @BidDate)",
        new {BidderId = bid.BidderId, AuctionId = bid.AuctionId, BidAmount = bid.BidAmount, BidDate = bid.BidDate});
    }
    

    public static void PayForAuction(UserPayment uP)
    {
        using var db = Database.Create();

        db.Execute(
            """
            insert into UserPayments(UserId, CreditCardNr, CVC, AuctionId, PaidDate, PaymentAmount, IsPaid)
            values(@UserId, @CreditCardNr, @CVC, @AuctionId, @PaidDate, @PaymentAmount, @IsPaid)

            """, new{UserId = uP.UserId, CreditCardNr = uP.CreditCardNr, CVC = uP.CVCNr, AuctionId = uP.AuctionId, PaidDate = uP.PaidDate, PaymentAmount = uP.PaymentAmount, IsPaid = uP.isPaid}

        );

    }

    public static void SetAuctionStatus(int statusId, UserPayment uP)
    {
        using var db = Database.Create();

        db.Execute("update Auction set StatusId = @StatusId where Id = @AuctionId", new {StatusId = statusId, AuctionId = uP.AuctionId});
    }
}

class SQL_Query
{
    public static bool EmailValidCheck(string email)
    {
        bool isValid = false;

        using var db = Database.Create();

        isValid = db.ExecuteScalar<bool>("select exists(select 1 from User where Email = @Email)"
        , new {Email = email});

        return isValid;

    }

    public static bool PasswordValidCheck(string password)
    {
        bool isValid = false;

        using var db = Database.Create();

        isValid = db.ExecuteScalar<bool>("select exists(select 1 from User where Password = @Password)"
        , new {Password = password});

        return isValid;
    }

    public static int GetUserIdFromEmail(string email)
    {
        using var db = Database.Create();

        int id = db.QuerySingle<int>("select Id from User " +
        "where Email = @Email", new {Email = email});

        return id;

    }

    public static string GetUserNameFromId(int id)
    {
        using var db = Database.Create();
        string name = db.QuerySingle<string>("select Name from User "
        + "where Id = @Id", new{Id = id});

        return name;

    }

    public static List<Auctionh> ShowUserAuctions(int UserId)
    {
        using var db = Database.Create();

        var auctions = db.Query<Auctionh>("Select * from Auction where SellerId = @userId"
        , new{userId = UserId}).ToList();

        return auctions;


    }

    public static List<Auctionh> ShowActiveAuctions()
    {
        using var db = Database.Create();

        var auctions = db.Query<Auctionh>("Select * from Auction where StatusId = 1").ToList();

        return auctions;

    }

    public static List<Bid> ShowUserBids(int userId)
    {
        using var db = Database.Create();

          var bids = db.Query<Bid>(
        """
        SELECT b.AuctionId, MAX(b.BidAmount) AS BidAmount, MAX(b.BidDate) AS BidDate, a.Name AS AuctionName
        FROM Bid b
        JOIN Auction a ON a.Id = b.AuctionId
        WHERE b.BidderId = @UserId
        GROUP BY b.AuctionId, a.Name
        """,
        new { UserId = userId }
        ).ToList();

        foreach(var bid in bids)
        {
            decimal? highest = GetHighestBid(bid.AuctionId);
            bid.IsOutbid = highest > bid.BidAmount;
        }

        return bids;
    }

    public static decimal? GetHighestBid(int auctionid)
    {
        using var db = Database.Create();

        return db.ExecuteScalar<decimal?>(
            "select max(BidAmount) from Bid where AuctionId = @AuctionId",
            new {AuctionId = auctionid});

    }

    public static List<Auctionh> ShowWatchlistAuctions(User user)
    {
        using var db = Database.Create();

        var auctions = db.Query<Auctionh>(
        """
        select * from Auction
        join Watchlist on Watchlist.AuctionId = Auction.Id 
        where Watchlist.UserId = @UserId

        """, new{UserId = user.id}
        ).ToList();

        return auctions;
    }

    public static List<Bid> ShowAuctionBidHistory(Auctionh auction)
    {
        using var db = Database.Create();

        var bids = db.Query<Bid>(
        """"
        
        select b.*, a.Name as AuctionName
        from Bid b
        join Auction a on b.AuctionId = a.Id
        where a.id = @AuctionId
        """" , new{AuctionId = auction.Id}
        ).ToList();

        return bids;
    }

    
    public static List<Auctionh> ShowUserWonAuctions(User user)
    {
        using var db = Database.Create();

        var auctions = db.Query<Auctionh>(
            """"

            select a.EndDate, a.Name, a.Id as Id, b.BidAmount as HighestBid
            from Auction a
            join Bid b on b.AuctionId = a.Id
            where b.BidderId = @UserId and StatusId = 2

            """", new {UserId = user.id}

        ).ToList();

        return auctions;

        }

    
   
}