namespace SkipBo.Core;

public class Pile
{
    protected List<Card> cards = [];
    public int CardsInPile => cards.Count;

    protected Card Draw()
    {
        if (CardsInPile == 0)
        {
            throw new InvalidOperationException("Pile is empty");
        }

        Card card = cards[^1];
        cards.RemoveAt(cards.Count - 1);
        return card;
    }

    protected Card GetTopCard()
    {
        if (CardsInPile == 0)
        {
            throw new InvalidOperationException("Pile is empty");
        }
        return cards[^1];
    }
}