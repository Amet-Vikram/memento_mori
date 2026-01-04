public class ColorPal
{
    ConsoleColor defaultColor = ConsoleColor.Gray;
    public void WriteLnBlue(string text)
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine(text);
        Console.ForegroundColor = defaultColor;
    }

    public void WriteBlue(string text)
    {
        Console.ForegroundColor = ConsoleColor.Blue;
        Console.Write(text);
        Console.ForegroundColor = defaultColor;
    }

    public void WriteLnGreen(string text)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(text);
        Console.ForegroundColor = defaultColor;
    }

    public void WriteGreen(string text)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.Write(text);
        Console.ForegroundColor = defaultColor;
    }

    public void WriteLnRed(string text)
    {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.WriteLine(text);
        Console.ForegroundColor = defaultColor;
    }
    public void WriteRed(string text)
    {
        Console.ForegroundColor = ConsoleColor.DarkRed;
        Console.Write(text);
        Console.ForegroundColor = defaultColor;
    }

    public void WriteLnYellow(string text)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(text);
        Console.ForegroundColor = defaultColor;
    }
    public void WriteYellow(string text)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write(text);
        Console.ForegroundColor = defaultColor;
    }

    public void WriteLnWhite(string text)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine(text);
        Console.ForegroundColor = defaultColor;
    }

    public void WriteWhite(string text)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.Write(text);
        Console.ForegroundColor = defaultColor;
    }

    public void WriteLnGray(string text)
    {
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.WriteLine(text);
        Console.ForegroundColor = defaultColor;
    }

    public void WriteGray(string text)
    {
        Console.ForegroundColor = ConsoleColor.Gray;
        Console.Write(text);
        Console.ForegroundColor = defaultColor;
    }

    public void WriteLnWithColor(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ForegroundColor = defaultColor;
    }

    public void WriteWithColor(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ForegroundColor = defaultColor;
    }

    public void PlayRollingSequence(ConsoleColor? color)
    {
        for (int i = 0; i <= 2; i++)
        {
            Console.ForegroundColor = color ?? ConsoleColor.White;
            Console.Write(".");
            Thread.Sleep(1000);
            Console.ForegroundColor = defaultColor;
        }

    }

    public void AnimateTypedOut(string text, ConsoleColor? color = null)
    {
        Console.ForegroundColor = color ?? ConsoleColor.White;

        foreach (var character in text)
        {
            Console.Write(character);
            Thread.Sleep(10);
        }
        Console.WriteLine();
        //Console.ReadLine();
        Console.ForegroundColor = defaultColor;
    }
}