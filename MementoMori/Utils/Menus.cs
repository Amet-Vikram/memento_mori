using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public enum MenuType
{
    AtkGesture,
    Contingencies,
    Item
}
public class Menus
{
    ColorPal cp = new ColorPal();
    List<string> gestureChoices = ["Stone", "Paper", "Scissors"];
    List<string> contingencyChoices = ["Attack", "Use Item", "Retreat"];

    Items[] itemChoices = {
        new HealthFlask(name :"Small Health Flask", description: "Heal 25", rollTarget: 2, buffValue: 25),
        new HealthFlask(name: "Large Health Flask", description: "Heal 50", rollTarget: 4, buffValue: 50),
        new StrengthPotion(name: "Sharpen Weapon", description: "Add 10 Damage", rollTarget: 9, buffValue: 10),
        new StrengthPotion(name: "Focus", description: "Add 5 Damage", rollTarget: 6, buffValue: 5)
    };


    public int viewAndRead(MenuType type)
    {
        int resolvedIndex = 0;

        switch (type)
        {
            case MenuType.AtkGesture:
                resolvedIndex = showAndPickAnItem(menuOptions: gestureChoices);
                break;
            case MenuType.Contingencies:
                resolvedIndex = showAndPickAnItem(menuOptions: contingencyChoices);
                break;
            case MenuType.Item:
                resolvedIndex = showAndPickAnItem(menuOptions: itemChoices.Select(o => o.Name).ToList());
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
        // 

        int? choice = null;

        while (choice == null)
        {
            Console.Write("Enter your choice:");

            choice = int.Parse(Console.ReadLine()); //<-- Use Try Parse
            if (choice == null)
            {
                cp.WriteRed("Please enter your choice...");
            }
            if (choice > menuOptions.Count || choice < 0)
            {
                cp.WriteRed("Invalid Choice. Enter Again.");
                choice = null;
            }
        }

        return choice.Value - 1;
    }
}
