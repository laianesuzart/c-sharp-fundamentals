namespace c_sharp_fundamentals;

public class Calculator(double a, double b)
{
    public double Add()
    {
        return a + b;
    }

    public double Subtract()
    {
        return a - b;
    }

    public double Multiply()
    {
        return a * b;
    }

    public (double? value, string message) Divide()
    {
        if (b != 0)
        {
            return (a / b, "success");
        }

        return (null, "Division by 0 is not possible.");
    }

    public double Mean()
    {
        return (a + b) / 2;
    }
}
