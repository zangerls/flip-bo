namespace SkipBo.Core.Tests;

public class StockPileTests
{
    [Theory]
    [InlineData(-1)]
    [InlineData(StockPile.MIN_STOCK_PILE_COUNT - 1)]
    [InlineData(StockPile.MAX_STOCK_PILE_COUNT + 1)]
    public void Constructor_WithInvalidSize_Throws(int size)
    {
        DrawPile drawPile = new DrawPile();

        Assert.Throws<ArgumentOutOfRangeException>(() => new StockPile(drawPile, size));
    }

    [Theory]
    [InlineData(StockPile.MIN_STOCK_PILE_COUNT)]
    [InlineData(StockPile.MAX_STOCK_PILE_COUNT)]
    [InlineData(10)]
    public void Constructor_WithValidValue_AssumesSize(int size)
    {
        DrawPile drawPile = new DrawPile();

        Assert.Equal(size, new StockPile(drawPile, size).CardsInPile);
    }

    [Fact]
    public void PileIsEmpty_WhenPileIsEmpty_ReturnsTrue()
    {
        DrawPile drawPile = new DrawPile();
        StockPile stockPile = new StockPile(drawPile, 1);
        stockPile.Draw();

        Assert.True(stockPile.PileIsEmpty);
    }

    [Fact]
    public void PileIsEmpty_WhenPileIsNotEmpty_ReturnsFalse()
    {
        DrawPile drawPile = new DrawPile();
        StockPile stockPile = new StockPile(drawPile, 10);
        stockPile.Draw();

        Assert.False(stockPile.PileIsEmpty);
    }
}