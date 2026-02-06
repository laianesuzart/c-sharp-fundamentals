namespace c_sharp_fundamentals.Utils;

public class Read
{
    public static string ReadString(string message)
    {
        Console.WriteLine(message);
        string input = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(input))
        {
            input = Console.ReadLine();
        }
        return input;
    }

    public static double ReadDouble(string message)
    {
        double output;
        Console.Write(message);

        while (!double.TryParse(Console.ReadLine(), out output))
        {
            Console.Write("Invalid value! Type a number: ");
        }
        return output;
    }
}
