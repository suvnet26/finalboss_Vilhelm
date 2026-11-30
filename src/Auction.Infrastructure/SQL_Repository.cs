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

class SQL_Query
{
    public static bool EmailValidCheck(string email)
    {
        bool isValid = false;

        using var db = Database.Create();

        isValid = db.ExecuteScalar<bool>("select exists(select 1 from User where Email @Email)"
        , new {Email = email});

        return isValid;

    }

    public static bool PasswordValidCheck(string password)
    {
        bool isValid = false;

        using var db = Database.Create();

        isValid = db.ExecuteScalar<bool>("select exists(select 1 from User where Password @Password)"
        , new {Password = password});

        return isValid;
    }
}