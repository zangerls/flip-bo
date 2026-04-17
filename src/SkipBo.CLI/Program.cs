using SkipBo.Core;

class Program
{
    public static void Main(string[] args)
    {
        Game game = new Game(["Alice", "Bob"], 10);
        game.StartGame();
    }
}