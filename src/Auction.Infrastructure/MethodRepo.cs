namespace Auction.Infrastructure;


class MethodRepo
{
    
    public static decimal GetMinimumBid(decimal currentBid)
    {
        decimal minimum;

        if(currentBid <= 100)
        {
            minimum = currentBid + 1;

            return minimum;
        }
        else if(currentBid <= 199)
        {
            minimum = currentBid + 5;

            return minimum;
        }
        else if(currentBid <= 499)
        {
            minimum = currentBid + 15;
            return minimum;
        }
        else if(currentBid <= 999)
        {
            minimum = currentBid + 20;
            return minimum;
        }
        else if(currentBid <= 2499)
        {
            minimum = currentBid + 40;
            return minimum;
        }
        else if(currentBid <= 4999)
        {
            minimum = currentBid + 100;
            return minimum;
        }
        else if(currentBid <= 9999)
        {
            minimum = currentBid + 250;
            return minimum;
        }
        else // 10000 and above
        {
            minimum = currentBid + 500;
            return minimum;
        }

       
        
    }


}