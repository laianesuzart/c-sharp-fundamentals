using c_sharp_fundamentals.Utils;

namespace c_sharp_fundamentals;

class Program
{
    static void Main()
    {
        User.Welcome();
        User.Fullname();

        double v1 = Read.ReadDouble("Type a number: ");
        double v2 = Read.ReadDouble("Type another number: ");

        var calc = new Calculator(v1, v2);
        var (divisonResult, message) = calc.Divide();

        Console.WriteLine($"Addition: {calc.Add()}");
        Console.WriteLine($"Subtraction: {calc.Subtract()}");
        Console.WriteLine($"Multiplication: {calc.Multiply()}");
        Console.WriteLine(divisonResult.HasValue ? $"Division: {divisonResult}" : message);
        Console.WriteLine($"Mean: {calc.Mean()}");

        string inputToCount = Read.ReadString("Write something:");
        Console.WriteLine($"Caracters on that text: {Caracter.Count(inputToCount)}\n");

        string carPlate = Read.ReadString("Insert your car plate:");
        bool isValidPlate = ValidateCarPlate(carPlate);

        Console.WriteLine($"Valid car plate: {isValidPlate}\n");

        DateTime now = DateTime.Now;
        Console.WriteLine("Time now:");
        Console.WriteLine(now.ToString("F"));
        Console.WriteLine(now.ToString("dd/MM/yyyy"));
        Console.WriteLine(now.ToString("HH"));
        Console.WriteLine(now.ToString("dd/MMMM/yyyy"));
    }

    static bool ValidateCarPlate(string carPlate)
    {
        if (carPlate.Length != 7 || !carPlate.All(char.IsLetterOrDigit)) return false;
        if (!carPlate[..3].All(char.IsLetter)) return false;
        if (!carPlate[^4..].All(char.IsDigit)) return false;
        return true;
    }
}