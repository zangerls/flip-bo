namespace SkipBo.Core.Tests;

public class PlayerTests
{
    [Fact]
    public void Constructor_WhenCalled_HasFourEmptyDiscardPiles()
    {
        DrawPile drawPile = new DrawPile();
        StockPile stockPile = new StockPile(drawPile, 20);
        Player player = new Player("Player 1", stockPile);

        Assert.Equal(4, player.DiscardPiles.Length);
        Assert.All(player.DiscardPiles, dp => Assert.Equal(0, dp.CardsInPile));
    }

    [Fact]
    public void Constructor_WhenCalled_HasStockPileWithCorrectSize()
    {
        DrawPile drawPile = new DrawPile();
        int stockPileSize = 20;
        StockPile stockPile = new StockPile(drawPile, stockPileSize);
        Player player = new Player("Player 1", stockPile);

        Assert.Equal(stockPileSize, player.StockPile.CardsInPile);
    }

    [Fact]
    public void Constructor_WhenCalled_HasEmptyHand()
    {
        DrawPile drawPile = new DrawPile();
        StockPile stockPile = new StockPile(drawPile, 20);
        Player player = new Player("Player 1", stockPile);

        Assert.Equal(0, player.Hand.CardsInHand);
    }
}