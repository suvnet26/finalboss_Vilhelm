class FakeMethod
{
    public static string LogIn(string email, string email2, string password, string password2)
    {
        if(email == email2 && password == password2)
        {
            return "value";
        }
        else return "no";
    }
}