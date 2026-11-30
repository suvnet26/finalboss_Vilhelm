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
}