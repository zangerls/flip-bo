namespace SkipBo.Core.Tests;

public class BuildPileTests
{
    [Theory]
    [InlineData(Card.Min)]
    [InlineData(Card.Max)]
    [InlineData(Card.Wild)]
    public void AddCard_WhenPileIsFull_Throws(int value)
    {
        BuildPile buildPile = new BuildPile();
        for (int i = 1; i <= Card.Max; i++) buildPile.AddCard(new Card(i));

        Assert.Throws<InvalidOperationException>(() => buildPile.AddCard(new Card(value)));
    }

    [Fact]
    public void AddCard_WhenCardIsWild_AddsCard()
    {
        BuildPile buildPile = new BuildPile();
        buildPile.AddCard(new Card(Card.Wild));

        Assert.Equal(1, buildPile.CardsInPile);
    }

    [Fact]
    public void AddCard_WhenNotNextInSequence_Throws()
    {
        BuildPile buildPile = new BuildPile();
        buildPile.AddCard(new Card(Card.Min));

        Assert.Throws<InvalidOperationException>(() => buildPile.AddCard(new Card(5)));
    }

    [Fact]
    public void AddCard_WhenNextInSequence_AddsCard()
    {
        BuildPile buildPile = new BuildPile();
        buildPile.AddCard(new Card(Card.Min));
        buildPile.AddCard(new Card(Card.Min + 1));

        Assert.Equal(2, buildPile.CardsInPile);
    }

    [Fact]
    public void CanPlayCard_WhenPileIsFull_ReturnFalse()
    {
        BuildPile buildPile = new BuildPile();
        for (int i = 1; i <= Card.Max; i++) buildPile.AddCard(new Card(i));

        Assert.False(buildPile.CanPlayCard(new Card(Card.Wild)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void CanPlayCard_WhenCardIsWild_ReturnTrue(int cards)
    {
        BuildPile buildPile = new BuildPile();
        for (int i = 0; i < cards; i++) buildPile.AddCard(new Card(Card.Wild));

        Assert.True(buildPile.CanPlayCard(new Card(Card.Wild)));
    }

    [Fact]
    public void CanPlayCard_WhenNextInSequence_ReturnsTrue()
    {
        BuildPile buildPile = new BuildPile();

        Assert.True(buildPile.CanPlayCard(new Card(Card.Min)));
    }

    [Fact]
    public void CanPlayCard_WhenNotNextInSequence_ReturnsFalse()
    {
        BuildPile buildPile = new BuildPile();

        Assert.False(buildPile.CanPlayCard(new Card(5)));
    }

    [Fact]
    public void ClearPile_WhenCleared_IsEmpty()
    {
        BuildPile buildPile = new BuildPile();

        int size = 5;
        for (int i = 0; i < size; i++) buildPile.AddCard(new Card(Card.Wild));

        Assert.Equal(size, buildPile.CardsInPile);
        buildPile.ClearPile();
        Assert.Equal(0, buildPile.CardsInPile);
    }

    [Fact]
    public void ClearPile_WhenCleared_ReturnsCards()
    {
        BuildPile buildPile = new BuildPile();

        for (int i = 0; i < Card.Max; i++) buildPile.AddCard(new Card(Card.Wild));

        Assert.Equal(Card.Max, buildPile.CardsInPile);
        var usedCards = buildPile.ClearPile();

        Assert.Equal(Card.Max, usedCards.Count);
        Assert.Equal(Card.Wild, usedCards[0].Value);
    }
}