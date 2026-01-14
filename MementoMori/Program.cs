using System.Text;

namespace MementoMori
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game();
            // Set Encoding to enable emojis on cconsole
            Console.OutputEncoding = Encoding.UTF8;
            Input input = new Input();
            ChoiceUtil choiceUtil = new ChoiceUtil();
            List<string> menuCoices = choiceUtil.menuChoices;


            // PRINT WELCOME SCREEN 
            input.printLogo();
            // Show Menu Options
            int playerChoiceIndex = input.showAndPickAnItem(choiceUtil.menuChoices, true);

            // CONTENTS OF MENU : 
            // 1. Start New Game
            // 2. Resume Game (If it exixts)
            // 3. Achievements and Stats (Will display recorded Stats..)
            if (menuCoices[playerChoiceIndex] == choiceUtil.sNewGame)
            {
                // TODO: Warn player that saved game will be lost.
                game.run(isNewGame: true);
            }
            else if (menuCoices[playerChoiceIndex] == choiceUtil.sResumeGame)
            {
                game.run(isNewGame: false);
            }
            else if (menuCoices[playerChoiceIndex] == choiceUtil.sStats)
            {
                Console.WriteLine("Game Stats not implemented..");
            }
        }
    }
}

