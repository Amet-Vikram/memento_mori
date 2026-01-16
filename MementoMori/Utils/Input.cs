using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Input
{
    public Input() { }

    ColorPal cp = new ColorPal();


    public int showAndPickAnItem(List<string> menuOptions, bool clearConsole = true)
    {
        cp.WriteLnYellow("\n----------Choices-----------");
        for (int i = 0; i < menuOptions.Count; i++)
        {
            cp.WriteLnYellow($"{i + 1}. {menuOptions[i]}");
        }
        cp.WriteLnYellow("----------------------------");


        int? choice = null;

        while (choice == null)
        {
            Console.Write(">");

            bool didParse = int.TryParse(Console.ReadLine(), out int parsedChoice);

            if (didParse)
            {
                choice = parsedChoice;
                if (choice > menuOptions.Count || choice < 0)
                {
                    cp.WriteLnRed("Invalid Choice. Pick a number from the list.");
                    choice = null;
                }
            }
            else
            {
                cp.WriteLnRed("Please enter your choice...");
            }
        }

        if (clearConsole)
        {
            Console.Clear();
        }
        return choice.Value - 1;
    }

    public int showAndPickAnItemWithDescription(List<string> menuOptions, List<string> descriptions, bool clearConsole = true)
    {
        if (menuOptions.Count != descriptions.Count) throw new Exception("Item or description missing.");

        cp.WriteLnYellow("\n----------Choices-----------");
        for (int i = 0; i < menuOptions.Count; i++)
        {
            cp.WriteLnYellow($"{i + 1}. {menuOptions[i]}");
            cp.WriteLnGray($"   -{descriptions[i]}");
        }
        cp.WriteLnYellow("----------------------------");


        int? choice = null;

        while (choice == null)
        {
            Console.Write(">");

            bool didParse = int.TryParse(Console.ReadLine(), out int parsedChoice);

            if (didParse)
            {
                choice = parsedChoice;
                if (choice > menuOptions.Count || choice < 0)
                {
                    cp.WriteLnRed("Invalid Choice. Pick a number from the list.");
                    choice = null;
                }
            }
            else
            {
                cp.WriteLnRed("Please enter your choice...");
            }
        }

        if (clearConsole)
        {
            Console.Clear();
        }
        return choice.Value - 1;
    }

    public void printLogo()
    {
        string logo = "                                           __                                                  \r\n /'\\_/`\\                                  /\\ \\__             /'\\_/`\\                 __        \r\n/\\      \\     __    ___ ___      __    ___\\ \\ ,_\\   ___     /\\      \\    ___   _ __ /\\_\\       \r\n\\ \\ \\__\\ \\  /'__`\\/' __` __`\\  /'__`\\/' _ `\\ \\ \\/  / __`\\   \\ \\ \\__\\ \\  / __`\\/\\`'__\\/\\ \\      \r\n \\ \\ \\_/\\ \\/\\  __//\\ \\/\\ \\/\\ \\/\\  __//\\ \\/\\ \\ \\ \\_/\\ \\L\\ \\   \\ \\ \\_/\\ \\/\\ \\L\\ \\ \\ \\/ \\ \\ \\  __ \r\n  \\ \\_\\\\ \\_\\ \\____\\ \\_\\ \\_\\ \\_\\ \\____\\ \\_\\ \\_\\ \\__\\ \\____/    \\ \\_\\\\ \\_\\ \\____/\\ \\_\\  \\ \\_\\/\\_\\\r\n   \\/_/ \\/_/\\/____/\\/_/\\/_/\\/_/\\/____/\\/_/\\/_/\\/__/\\/___/      \\/_/ \\/_/\\/___/  \\/_/   \\/_/\\/_/\r\n                                                                                               \r\n                                                                                               ";
        cp.WriteLnGreen(logo);

    }
}
