namespace Auction.UI;
using Auction.Core;
using Auction.Infrastructure;

class UserMethods
{
    public static void ShowActiveAuctions(User user)
    {
        List<Auctionh> auctions = SQL_Query.ShowActiveAuctions();

        Console.WriteLine("\n --Active auctions--");


        for(int i = 0; i < auctions.Count; i++)
        {   
            Auctionh item = auctions[i];

            decimal? highest = SQL_Query.GetHighestBid(item.Id);

            Console.WriteLine("---------------");
            Console.WriteLine($"[{i +1}] {item.Name}");
            Console.WriteLine($"StartPrice: {item.StartPrice}");
            Console.WriteLine($"Start Date: {item.StartDate}");
            Console.WriteLine($"End Date: {item.EndDate}");
            Console.WriteLine($"Current Highest Bid: {(highest == null? "No bids yet" : highest)}");
        }

        

        Console.WriteLine("\nSelect an Auction to make a bid or see bid history ([0] cancel)");
        int val;
        while (true)
        {
            string input = Console.ReadLine() ?? "";
            if(input == "0") return;
            if(int.TryParse(input, out val) && val >= 1 && val <= auctions.Count) break;
            Console.WriteLine("Invalid choice, try again: ");
        }

        Auctionh selected = auctions[val -1];

        Console.WriteLine("\n [1] to make a bid. [2] to see bid history. [0] to cancel");
        int choice;
        while(true)
        {
            string input = Console.ReadLine() ?? "";
            if(input == "0") return;
            if(int.TryParse(input, out choice) && choice < 3) break;
            Console.WriteLine("Invalid choice, try again: ");
        }
        
        
        switch (choice)
        {
            case 1:

                //Kollar om användaren försöker lägga ett bud på sin egna auktion
                if(selected.SellerId == user.id)
                {
                Console.WriteLine("You can't bid on your own auction");
                Console.ReadKey();
                return;
                }
                // Ange bud 
                 MakeBid(selected, user);
                break;
            case 2:

            ShowBidHistory(selected);
                break;
        }

        


    }

    public static void ShowUserListedAuctions(User user)
    {
        int userId = user.id;
        

        List<Auctionh> auctions = SQL_Query.ShowUserAuctions(userId);

       
        Console.WriteLine("\n --These are your current auctions--");

        for(int i = 0; i < auctions.Count; i++)
        {   

            Auctionh item = auctions[i];

            decimal? highest = SQL_Query.GetHighestBid(item.Id);

            Console.WriteLine("---------------");
            Console.WriteLine($"Name: {item.Name}");
            Console.Write($" - StartPrice: {item.StartPrice}");
            Console.Write($" - Start Date: {item.StartDate}");
            Console.Write($" - End Date: {item.EndDate}");
            Console.Write($" - Current Highest Bid: {highest}");
        }

        Console.WriteLine("\n\n\nPress any key to continue...");
        Console.ReadKey();

    }
   

    public static void CreateAuction(User user)
    {
        Console.Clear();
        Console.WriteLine("\n[0] To Cancel \n---Create Auction---");
        Auctionh auction = new();
        auction.SellerId = user.id;
        Console.WriteLine("Enter Auction Item Name: ");
        string input = Console.ReadLine();
        if(input == "0") return; // Avbryt
        auction.Name = input;

        decimal Price;
        Console.WriteLine("Start price: ");
        while(true)
        {
            input = Console.ReadLine() ?? "";
            if(input == "0") return; // Avbryt
            if(decimal.TryParse(input, out Price)) break;
            Console.WriteLine("Invalid Price");
        }
        auction.StartPrice = Price;


        DateTime date;
        Console.WriteLine("Enter Start Date (yyyy-mm-dd): ");
        while(true)
        {
            input = Console.ReadLine() ?? "";
            if(input == "0") return; // Avbryt
            if(DateTime.TryParse(input, out date)) break;
            Console.WriteLine("Invalid date, try again (yyyy-mm-dd): ");
        }
        auction.StartDate = date;

        Console.WriteLine("How many days should the Auction go on for?: ");
        int days;
        while(true)
        {
            input = Console.ReadLine() ?? "";
            if(input == "0") return; // Cancel
            if(int.TryParse(input, out days)) break;
            Console.WriteLine("Invalid amount of days");
        }

        auction.EndDate = date.AddDays(days);

        Console.Clear();
        Console.WriteLine("\n Your Auction: ");
        Console.WriteLine($"Name: {auction.Name}");
        Console.WriteLine($"Start Price: {auction.StartPrice}");
        Console.WriteLine($"Start Date: {auction.StartDate}");
        Console.WriteLine($"End Date: {auction.EndDate}");

        Console.WriteLine("Create and Publish Auction? (y/n)");
        Console.WriteLine("(n) will return to User Menu and not save Auction: ");

        input = Console.ReadLine();
        if(input == "0" || input == "n") return;
        else if (input == "y")
        {
            auction.StatusId = 1;
            SQL_Execute.CreateAuction(auction);
            
        }

    }


    public static void ShowUserBids(User user)
    {
        int userId = user.id;
        Console.WriteLine("---Current Bids---");   
        List<Bid> bids = SQL_Query.ShowUserBids(userId);
        List<Auctionh> auctions = SQL_Query.ShowActiveAuctions();
        
        
        for(int i = 0; i < bids.Count; i++)
        {
            Bid item = bids[i];

            string status = item.IsOutbid ? "OUTBID" : "Leading";
            
            Console.WriteLine($"[{i +1}] Auction name: {item.AuctionName} - Bid Amount: "+
            $"{item.BidAmount} - Bid Date: {item.BidDate} - {status}");
        }
        //Användaren ska nu kunna välja en Auktion dom är outbid på

        Console.WriteLine("\n Select an Outbid Auction to make a bid ([0] cancel)");

        int val;

        while(true)
        {
            string input = Console.ReadLine() ?? "";
            if(input == "0") return;
            if(int.TryParse(input, out val) && val >= 1 && val <= bids.Count && bids[val-1].IsOutbid) break;
            Console.WriteLine("Invalid choice, try again: ");
            
        }

        Bid selectedBid = bids[val-1];
        Auctionh? auction = auctions.FirstOrDefault(a => a.Id == selectedBid.AuctionId);

        MakeBid(auction, user);
        

       

    }

    public static void MakeBid(Auctionh selected, User user)
    {

        // kolla om användaren redan har bud på auktionen.
        List<Bid> bids = SQL_Query.ShowUserBids(user.id);

        foreach(var item in bids)
        {
            if(item.AuctionId == selected.Id && !item.IsOutbid)
            {
                Console.WriteLine("You already have a bid on this item");
                Console.WriteLine("Press any key to continue...");
                Console.ReadKey();
                return;
            }
        }


        decimal minimum = MethodRepo.GetMinimumBid(SQL_Query.GetHighestBid(selected.Id) ?? selected.StartPrice);


        Console.WriteLine($"Enter your bid (must be higher than {minimum}) ([0] Cancel)");
        decimal amount;
        while(true)
        {
            string input = Console.ReadLine() ?? "";
            if(input == "0") return;
            if(decimal.TryParse(input, out amount ) && amount > minimum) break;
            Console.WriteLine($"Invalid bid, must be a number higher than {minimum}: ");

        }
        Bid bid = new()
        {
            BidderId = user.id,
            AuctionId = selected.Id,
            BidAmount = amount,
            BidDate = DateTime.Now
        };

        SQL_Execute.PlaceBid(bid);

        Console.WriteLine($"Bid of {amount} placed on {selected.Name}");
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey();

    }


    public static void ShowWatchlist(User user)
    {

        List<Auctionh> auctions = SQL_Query.ShowWatchlistAuctions(user);

        Console.WriteLine("\n --Watchlist auctions--");


        for(int i = 0; i < auctions.Count; i++)
        {   
            Auctionh item = auctions[i];

            decimal? highest = SQL_Query.GetHighestBid(item.Id);

            Console.WriteLine("---------------");
            Console.WriteLine($"[{i +1}] {item.Name}");
            Console.WriteLine($"StartPrice: {item.StartPrice}");
            Console.WriteLine($"Start Date: {item.StartDate}");
            Console.WriteLine($"End Date: {item.EndDate}");
            Console.WriteLine($"Current Highest Bid: {(highest == null? "No bids yet" : highest)}");
        }

        Console.WriteLine("\n Select an auction to bid on or cancel [0]");

        int val;
        while(true)
        {
            string input = Console.ReadLine() ?? "";
            if(input == "0") return;
            if(int.TryParse(input, out val) && val >= 1 && val <= auctions.Count) break;
            Console.WriteLine("Invalid choice, try again: ");
        }

        Auctionh selectedAuction = auctions[val-1];
        Auctionh auction = auctions[selectedAuction.Id];

        MakeBid(auction, user);

    }

    private static void ShowBidHistory(Auctionh auction)
    {
        List<Bid> bids = SQL_Query.ShowAuctionBidHistory(auction);
        
        Console.WriteLine($"Bid History for {bids[0].AuctionName}");
        for(int i = 0; i < bids.Count; i++)
        {
            Console.WriteLine($"\nBid amount: {bids[i].BidAmount}");
            Console.WriteLine($"Bidder id: {bids[i].BidderId}");
            Console.WriteLine($"Bid date: {bids[i].BidDate}");
        }

        Console.WriteLine("\n\n\nPress any key to continue...");
        Console.ReadKey();

    }

    public static void ShowWonAuctions(User user)
    {
        Console.WriteLine("Here are your won auctions");

        // Visar alla auktioner som är över och användaren har högsta bud på.

        List<Auctionh> auctions = SQL_Query.ShowUserWonAuctions(user);

        for(int i = 0; i < auctions.Count; i++)
        {
            Console.WriteLine($"[{i+1}] Auction name: {auctions[i].Name}");
            Console.WriteLine($"Final price: {auctions[i].HighestBid}");
            Console.WriteLine($"Auction end date {auctions[i].EndDate}");
        }

        Console.WriteLine("Select and auction to make payment ([0] cancel)");


        
        int choice;
        while(true)
        {
            string input = Console.ReadLine() ?? "";
            if(input == "0") return;
            if(int.TryParse(input, out choice) && choice >= 1 && choice <= auctions.Count) break;
            Console.WriteLine("Invalid input, try again");
        }

        Auctionh selected = auctions[choice-1];

        UserPayment userPayment = new();
        userPayment.UserId = user.id;
        userPayment.AuctionId = selected.Id;
        userPayment.PaymentAmount = selected.HighestBid;

   

        Console.WriteLine("Enter credit card number: ");
        if (int.TryParse(Console.ReadLine(), out int creditCardNr)) userPayment.CreditCardNr = creditCardNr;
        
        Console.WriteLine("Enter CVC number: ");
        if (int.TryParse(Console.ReadLine(), out int CVCNr)) userPayment.CVCNr = CVCNr;

        Console.WriteLine($"Confirm payment for: {selected.Name} - {selected.HighestBid}");
        Console.WriteLine("[0] to cancel [1] to continue");

        while(true)
        {
        string input = Console.ReadLine() ?? "";
        if(input == "0") return;
        if(input == "1") break;
        Console.WriteLine("Invalid input, try again");
        }

        Console.WriteLine("Processing payment...");
        Payment.PayAuction(userPayment);

        Console.WriteLine($"Payment Complete for amount : {selected.HighestBid}");



    }
}