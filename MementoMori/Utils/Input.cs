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
}
