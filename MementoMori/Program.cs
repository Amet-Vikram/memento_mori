namespace MementoMori
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool didWin = false;
            RNGUtils dice = new RNGUtils();
            Console.WriteLine("Welcome to a wild adventure!!");

            Menus menus = new Menus();

            int choice = menus.viewAndRead(MenuType.Contingencies);

            Console.WriteLine($"You picked {choice}");

            //Console.WriteLine("\n\nWhat's your character called?");
            //string? playerName = null;

            //while (playerName == null)
            //{
            //    Console.Write("\nEnter name: ");
            //    playerName = Console.ReadLine();
            //    if (playerName == null)
            //    {
            //        Console.WriteLine("Invalid Name, try again.");
            //    }
            //}

            //Player player = new Player(playerName);


            //Console.WriteLine($"Here are your stats: {player.getPlayerStats()}");


            //Console.WriteLine("\n\nRoll 6 to win");
            //while (!didWin)
            //{
            //    Console.WriteLine("Press a key to Roll");
            //    Console.ReadKey();
            //    int roll = dice.rollDice();
            //    if (roll == 6)
            //    {
            //        didWin = true;
            //    }
            //}

            //Console.WriteLine("You Won!!!");
        }
    }

    /*
 __| |____________________________________________| |__
(__   ____________________________________________   __)
   | |                                            | |
   | |                                            | |
   | |                                            | |
   | |                                            | |
   | |                                            | |
   | |                                            | |
 __| |____________________________________________| |__
(__   ____________________________________________   __)
   | |                                            | |
     */
}
