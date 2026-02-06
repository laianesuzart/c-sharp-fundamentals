namespace c_sharp_fundamentals;

public class Caracter
{
    public static int Count(string value)
    {
        int count = 0;

        for (int i = 0; i < value.Length; i++)
        {
            char c = value[i];
            if (c != ' ') count++;
        }

        return count;
    }
}
