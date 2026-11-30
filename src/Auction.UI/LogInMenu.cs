namespace Auction.UI;
using Auction.Core;
using Auction.Infrastructure;

public class LogInMenu : IMenuOption
{
    public void Run()
    {
        string input = "";
        Console.Clear();
        bool isValid = false;
        
        while(input != "0")
        {
            User user = new();
            //Enter Email
            while(isValid == false)
            {
            
            Console.WriteLine("\n[0] Cancel");
            Console.WriteLine("Log In");
            Console.WriteLine("Enter Email");
            
            input = Console.ReadLine();

            if(input == "0") return; // Cancel → back to Main

            //Kollar om det finns en användare med angiven email
            // isValid = SQL_Query.EmailValidCheck(input);
        
            if(input == "test@email.com") isValid = true;

            if(isValid == true)
            {
                user.Email = input;
            }
            else if(isValid == false)
            {   
                Console.Clear();
               
                Console.WriteLine("\nIncorrect Email");

            }
        
            }
            input = "";
            isValid = false;
            //Ange Lösenord
            while(isValid == false)
            {
                Console.Clear();
                Console.WriteLine("\n[0] Cancel");
                Console.WriteLine("Log In");
                Console.WriteLine("Enter Password");

                input = Console.ReadLine();

                if(input == "0") return; // Cancel → back to Main

                //Kollar lösenordet
                //sValid = SQL_Query.PasswordValidCheck(input);
                if(input == "1234") isValid = true;

                if(isValid == true)
                {
                    user.Password = input;
                }
                else if(isValid == false)
                {
                    Console.Clear();
          
                    Console.WriteLine("\nIncorrect password");

                }
            }
            UserMenu userMenu = new(user);

            userMenu.Run();

            return;

            
        }

    }


    public override string ToString()
    {
        return "[1] Log in";
    }
}