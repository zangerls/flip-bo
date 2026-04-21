namespace SkipBo.Core;

public class DrawPile : Pile, IDrawable
{
    private const int COUNT_PER_CARD_VALUE = 12;
    private const int SKIPBO_CARD_COUNT = 18;
    private static readonly Random random = new Random();
    public new Card Draw() => base.Draw();

    public void ShuffleCardsIntoPile(List<Card> incomingCards)
    {
        cards.AddRange(incomingCards);
        Shuffle();
    }

    private void Initialize()
    {
        for (int cardValue = Card.Min; cardValue <= Card.Max; cardValue++)
        {
            // 12 cards per number
            for (int i = 0; i < COUNT_PER_CARD_VALUE; i++)
            {
                cards.Add(new Card(cardValue));
            }
        }

        // 18 "Jokers"
        for (int i = 0; i < SKIPBO_CARD_COUNT; i++)
        {
            cards.Add(new Card(Card.Wild));
        }
    }

    public void Shuffle()
    {
        int n = cards.Count;
        while (n > 1)
        {
            n--;
            int k = random.Next(n + 1);
            (cards[n], cards[k]) = (cards[k], cards[n]);
        }
    }

    public DrawPile()
    {
        Initialize();
        Shuffle();
    }
}