using SkipBo.Core;

class Program
{
    public static void Main(string[] args)
    {
        int stockPileSize = 10;

        if (args.Length > 0 && int.TryParse(args[0], out int size)) stockPileSize = size;

        Game game = new Game(["Alice", "Bob"], stockPileSize);
        game.StartGame();
    }
}