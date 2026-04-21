namespace SkipBo.Core.Tests;

public class HandTests
{
    [Fact]
    public void AddCard_WhenHandIsFull_Throws()
    {
        Hand hand = new Hand();
        for (int i = 0; i < Hand.MAX_CARDS_IN_HAND; i++) hand.AddCard(new Card(Card.Wild));

        Assert.Throws<InvalidOperationException>(() => hand.AddCard(new Card(5)));
    }

    [Fact]
    public void AddCard_WhenHandIsNotFull_AddsCard()
    {
        Hand hand = new Hand();
        Card card = new Card(Card.Wild);
        hand.AddCard(card);

        Assert.Equal(1, hand.CardsInHand);
    }

    [Fact]
    public void CardIsInHand_WhenCardInHand_ReturnsTrue()
    {
        Hand hand = new Hand();
        Card card = new Card(5);
        hand.AddCard(card);

        Assert.True(hand.CardIsInHand(card));
    }

    [Fact]
    public void CardIsInHand_WhenCardNotInHand_ReturnsFalse()
    {
        Hand hand = new Hand();
        Card card = new Card(5);
        hand.AddCard(card);

        Assert.False(hand.CardIsInHand(new Card(2)));
    }

    [Fact]
    public void PlayCard_WhenCardNotInHand_Throws()
    {
        Hand hand = new Hand();

        Assert.Throws<InvalidOperationException>(() => hand.PlayCard(new Card(5)));
    }

    [Fact]
    public void PlayCard_WhenCardInHand_RemovesCard()
    {
        Hand hand = new Hand();

        int[] cardValues = [1, 5, 7, 7, 9];
        foreach (int cardValue in cardValues) hand.AddCard(new Card(cardValue));

        int handSize = hand.CardsInHand;
        hand.PlayCard(new Card(7));

        Assert.Equal(4, handSize - 1);
    }
}