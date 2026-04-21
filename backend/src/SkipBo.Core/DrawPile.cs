namespace SkipBo.Core;

public class DrawPile : Pile, IDrawable
{
    private static readonly Random random = new Random();
    public new Card Draw() => base.Draw();

    public void ShuffleCardsIntoPile(List<Card> incomingCards)
    {
        cards.AddRange(incomingCards);
        Shuffle();
    }

    private void Initialize()
    {
        for (int cardValue = 1; cardValue <= 12; cardValue++)
        {
            // 12 cards per number
            for (int i = 0; i < 12; i++)
            {
                cards.Add(new Card(cardValue));
            }
        }

        // 18 "Jokers"
        for (int i = 0; i < 18; i++)
        {
            cards.Add(new Card(-1));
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