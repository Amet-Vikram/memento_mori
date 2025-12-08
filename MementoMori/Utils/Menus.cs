using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public enum MenuType
{
    AtkGesture,
    Contingencies,
    Item,
    Directions,
}

public class Menus
{
    public Menus()
    {
        GestureChoices.AddRange([sRock, sPaper, sScissors]);
        ContingencyChoices.AddRange([sPunish, sUseItem]);
        DirectionChoices.AddRange(
            [
                Directions.North.ToString(),
                Directions.East.ToString(),
                Directions.South.ToString(),
                Directions.West.ToString(),
            ]
        );
    }
    ColorPal cp = new ColorPal();

    public string sRock = $"{Emoji.Mount_Fuji} Rock";
    public string sPaper = $"{Emoji.Scroll} Paper";
    public string sScissors = $"{Emoji.Scissors} Scissors";
    public string sPunish = "Punish";
    public string sUseItem = "Use Item";

    public List<string> ContingencyChoices = [];
    public List<string> GestureChoices = [];
    public List<string> DirectionChoices = [];

    public Items[] ItemChoices = {
        new HealthFlask(name :"Small Health Flask", description: "Heal 10", rollTarget: 2, buffValue: 10),
        new HealthFlask(name: "Large Health Flask", description: "Heal 20", rollTarget: 4, buffValue: 20),
        new StrengthPotion(name: "Sharpen Weapon", description: "Add 10 Damage", rollTarget: 9, buffValue: 10),
        new StrengthPotion(name: "Focus", description: "Add 5 Damage", rollTarget: 6, buffValue: 5)
    };


    public int viewAndReadMenu(MenuType type)
    {
        int resolvedIndex = 0;

        switch (type)
        {
            case MenuType.AtkGesture:
                resolvedIndex = showAndPickAnItem(menuOptions: GestureChoices);
                break;
            case MenuType.Contingencies:
                resolvedIndex = showAndPickAnItem(menuOptions: ContingencyChoices);
                break;
            case MenuType.Directions:
                resolvedIndex = showAndPickAnItem(menuOptions: DirectionChoices);
                break;
            case MenuType.Item:
                resolvedIndex = showAndPickAnItem(menuOptions: ItemChoices.Select(o => o.Name).ToList());
                break;
        }

        return resolvedIndex;
    }

    int showAndPickAnItem(List<string> menuOptions)
    {
        for (int i = 0; i < menuOptions.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {menuOptions[i]}");
        }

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

        return choice.Value - 1;
    }
}
