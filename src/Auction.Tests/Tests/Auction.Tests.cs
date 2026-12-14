using Auction.Core;
using Auction.Tests;


public class AuctionTests
{
    [Fact]
    public void login_NoRegisteredUser()
    {
        
        //arrange

        string email = "not a real mail";

        //act

        var user = new User();

        user.Email = "em@e.com";

        string response = FakeSQL.isEmailVaild(user.Email, email);        

        //assert 
        
        Assert.Equal($"No user found with {email}", response);

    }
}
