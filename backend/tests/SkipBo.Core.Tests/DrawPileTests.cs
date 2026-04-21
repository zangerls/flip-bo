namespace SkipBo.Core.Tests;

public class DrawPileTests
{
    [Fact]
    public void Constructor_WhenCalled_IsNotEmpty()
    {
        DrawPile drawPile = new DrawPile();

        Assert.NotEqual(0, drawPile.CardsInPile);
    }

    [Fact]
    public void Constructor_WhenCalled_ContainsCorrectCardCount()
    {
        DrawPile drawPile = new DrawPile();
        int numberCardCount = DrawPile.COUNT_PER_CARD_VALUE * (Card.Max - Card.Min + 1);

        Assert.Equal(numberCardCount + DrawPile.SKIPBO_CARD_COUNT, drawPile.CardsInPile);
    }

    [Fact]
    public void Constructor_WhenCalled_ContainsCorrectNumberOfSkipBos()
    {
        DrawPile drawPile = new DrawPile();

        int skipBos = 0;
        while (drawPile.CardsInPile > 0)
        {
            if (drawPile.Draw().Value == Card.Wild) skipBos++;
        }

        Assert.Equal(DrawPile.SKIPBO_CARD_COUNT, skipBos);
    }

    [Theory]
    [InlineData(Card.Min)]
    [InlineData(Card.Max)]
    [InlineData(6)]
    public void Constructor_WhenCalled_ContainsCorrectNumberOfNumberCard(int cardValue)
    {
        DrawPile drawPile = new DrawPile();

        int count = 0;
        while (drawPile.CardsInPile > 0)
        {
            if (drawPile.Draw().Value == cardValue) count++;
        }

        Assert.Equal(DrawPile.COUNT_PER_CARD_VALUE, count);
    }

    [Fact]
    public void ShuffleCardsIntoPile_WhenNoCardsAdded_RemainsAsIs()
    {
        DrawPile drawPile = new DrawPile();
        int size = drawPile.CardsInPile;

        List<Card> incomingCards = new List<Card>();
        drawPile.ShuffleCardsIntoPile(incomingCards);
        Assert.Equal(size, drawPile.CardsInPile);
    }

    [Fact]
    public void ShuffleCardsIntoPile_WhenCardsAdded_SizeIncreases()
    {
        DrawPile drawPile = new DrawPile();
        int size = drawPile.CardsInPile;

        List<Card> incomingCards = new List<Card>();

        int incomingSize = 5;
        for (int i = 1; i <= incomingSize; i++) incomingCards.Add(new Card(i));
        drawPile.ShuffleCardsIntoPile(incomingCards);

        Assert.Equal(size + incomingCards.Count, drawPile.CardsInPile);
    }
}