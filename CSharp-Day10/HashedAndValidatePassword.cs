using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

class HashedAndValidatePassword
{
    static string filePath = "file.txt";
    static void Main()
    {
        Console.WriteLine("1. Register");
        Console.WriteLine("2. Login");
        Console.Write("Choose option: ");
        int choice = int.Parse(Console.ReadLine());

        if (choice == 1)
        {
            RegisterUser();
        }
        else if (choice == 2)
        {
            LoginUser();
        }
        else
        {
            Console.WriteLine("Invalid choice");
        }
    }

    //Hash and Store Password
    static void RegisterUser()
    {
        Console.Write("Enter password: ");
        string password = Console.ReadLine();

        string hashedPassword = HashPassword(password);

        File.WriteAllText(filePath, hashedPassword);

        Console.WriteLine("Password stored securely (hashed).");
    }

    //Validate Login
    static void LoginUser()
    {
        if (!File.Exists(filePath))
        {
            Console.WriteLine("No registered user found.");
            return;
        }

        Console.Write("Enter password: ");
        string inputPassword = Console.ReadLine();
        string inputHash = HashPassword(inputPassword);

        string storedHash = File.ReadAllText(filePath);
        

        if (storedHash == inputHash)
        {
            Console.WriteLine("Login Successful ");
        }
        else
        {
            Console.WriteLine("Login Failed ");
        }
    }

    //SHA256 Hash Method
    static string HashPassword(string password)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = Encoding.UTF8.GetBytes(password);
            byte[] hash = sha256.ComputeHash(bytes);

            
            return Convert.ToBase64String(hash);
        }
    }
}