namespace SkipBo.Core.Tests;

public class CardTests
{
    [Theory]
    [InlineData(6)]
    [InlineData(Card.Min)]
    [InlineData(Card.Max)]
    [InlineData(Card.Wild)]
    public void Constructor_WithValidValue_SetsValue(int value)
    {
        Card card = new Card(value);
        Assert.Equal(value, card.Value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    [InlineData(-5)]
    public void Constructor_WithInvalidValue_Throws(int value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new Card(value));
    }

    [Theory]
    [InlineData(6)]
    [InlineData(Card.Min)]
    [InlineData(Card.Max)]
    [InlineData(Card.Wild)]
    public void IsValidCard_WithValidValue_ReturnsTrue(int value)
    {
        Assert.True(Card.IsValidCard(value));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    [InlineData(-5)]
    public void IsValidCard_WithInvalidValue_ReturnsFalse(int value)
    {
        Assert.False(Card.IsValidCard(value));
    }

    [Fact]
    public void ProvidedCardCanBePlayed_WhenTopCardIsMax_ReturnsFalse()
    {
        Card topCard = new Card(Card.Max);

        Assert.False(topCard.ProvidedCardCanBePlayed(new Card(1)));
        Assert.False(topCard.ProvidedCardCanBePlayed(new Card(Card.Wild)));
    }

    [Theory]
    [InlineData(Card.Min)]
    [InlineData(5)]
    [InlineData(Card.Max - 1)]
    public void ProvidedCardCanBePlayed_WhenPlayedCardIsWild_ReturnsTrue(int value)
    {
        Assert.True(new Card(value).ProvidedCardCanBePlayed(new Card(Card.Wild)));
    }

    [Theory]
    [InlineData(Card.Min, Card.Min + 1)]
    [InlineData(Card.Wild, Card.Wild)]
    [InlineData(4, 5)]
    [InlineData(Card.Max - 1, Card.Max)]
    public void ProvidedCardCanBePlayed_WhenNextInSequence_ReturnsTrue(int top, int played)
    {
        Assert.True(new Card(top).ProvidedCardCanBePlayed(new Card(played)));
    }

    [Theory]
    [InlineData(1, 3)]
    [InlineData(6, 6)]
    [InlineData(8, 7)]
    [InlineData(Card.Max, Card.Wild)]
    public void ProvidedCardCanBePlayed_WhenNotNextInSequence_ReturnsFalse(int top, int played)
    {
        Assert.False(new Card(top).ProvidedCardCanBePlayed(new Card(played)));
    }
}