namespace SkipBo.Core.Tests;

public class DiscardPileTests
{
    [Theory]
    [InlineData(Card.Min, 0)]
    [InlineData(Card.Min, 100)]
    [InlineData(Card.Max, 0)]
    [InlineData(Card.Max, 50)]
    [InlineData(Card.Wild, 0)]
    [InlineData(Card.Wild, 75)]
    public void AddCard_WhenCardIsAdded_SizeIncreases(int cardValue, int pileSize)
    {
        DiscardPile discardPile = new DiscardPile();
        for (int i = 0; i < pileSize; i++) discardPile.AddCard(new Card(Card.Wild));

        Assert.Equal(pileSize, discardPile.CardsInPile);

        discardPile.AddCard(new Card(cardValue));

        Assert.Equal(pileSize + 1, discardPile.CardsInPile);

    }
}