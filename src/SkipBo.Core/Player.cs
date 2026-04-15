namespace SkipBo.Core;

public class Player
{
    public string Name { get; init; }
    public DiscardPile[] DiscardPiles { get; init; }
    public StockPile StockPile { get; init; }
    public Hand Hand { get; init; }

    public Player(string name, StockPile stockPile)
    {
        Name = name;
        DiscardPiles = [new DiscardPile(), new DiscardPile(), new DiscardPile(), new DiscardPile()];
        StockPile = stockPile;
        Hand = new Hand();
    }

}