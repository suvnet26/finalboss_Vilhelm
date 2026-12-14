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

     [Fact]
    public void login_WrongPassword()
    {
        //arrange
        
        string password = "passwoard";

        //act

        var user = new User();

        user.Password = "password";

        string response = FakeSQL.isPasswordValid(user.Password, password);
        
        //assert

        Assert.Equal("Incorrect Password", response);
    }

    [Fact]
    public void login_Success()
    {
        //arrange

        string email = "em@e.com";
        string password = "password";

        //act

        var user = new User();
        user.Password = "password";
        user.Email = "em@e.com";

        string respone = FakeMethod.LogIn(user.Email, email, user.Password, password);

        //assert

        Assert.Equal("value", respone);

    }
}
