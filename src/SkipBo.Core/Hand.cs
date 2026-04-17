namespace SkipBo.Core;

public class Hand
{
    public const int MAX_CARDS_IN_HAND = 5;
    private List<Card> cards = new List<Card>();
    public IReadOnlyList<Card> Cards => cards;
    public int CardsInHand => cards.Count;
    public bool CardIsInHand(Card card) => cards.Contains(card);

    public void PlayCard(Card card)
    {
        if (CardsInHand == 0) throw new InvalidOperationException("No cards in hand");
        int indexOfCardInHand = cards.IndexOf(card);
        if (indexOfCardInHand == -1) throw new InvalidOperationException("Card not in hand");
        cards.RemoveAt(indexOfCardInHand);
    }

    public void AddCard(Card card)
    {
        if (CardsInHand >= MAX_CARDS_IN_HAND) throw new InvalidOperationException("Hand is already at capacity");
        cards.Add(card);
    }

    public override string ToString()
    {
        return string.Join(", ", cards);
    }
}