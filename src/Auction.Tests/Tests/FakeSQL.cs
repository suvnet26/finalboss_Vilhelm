public class FakeSQL
{
    
    public static string isEmailVaild(string useremail, string email)
    {
        if(email == useremail)
        {
            return "value";
        }
        else return $"No user found with {email}";
    }

}