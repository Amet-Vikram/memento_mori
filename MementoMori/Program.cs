using System.Text;

namespace MementoMori
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game();
            
            // TODO Add Menu to Load a save file or start a new Game

            // Set Encoding to enable emojis on cconsole
            Console.OutputEncoding = Encoding.UTF8;

            // Run the game
            game.run();
        }
    }
}

