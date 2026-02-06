using c_sharp_fundamentals.Utils;

namespace c_sharp_fundamentals;

public class User
{
    public static void Welcome()
    {
        string name = Read.ReadString("How would you prefer to be addressed?");
        Console.WriteLine($"Hello, {name}! A warm welcome!\n");
    }

    public static void Fullname()
    {
        string firstname = Read.ReadString("What's your fist name?");
        string lastname = Read.ReadString("What's your last name?");

        Console.WriteLine($"Fullname: {firstname} {lastname}\n");
    }
}