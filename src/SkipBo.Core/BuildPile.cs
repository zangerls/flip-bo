namespace SkipBo.Core;

public class BuildPile : Pile, IPeekable
{
    public bool PileIsFull => CardsInPile == 12;
    public void AddCard(Card card)
    {
        if (PileIsFull) throw new InvalidOperationException("Build pile is full and should be removed");

        if (card.Value == Card.Wild)
        {
            cards.Add(card);
        }
        else
        {

            if (card.Value - CardsInPile != 1)
            {
                throw new InvalidOperationException("Need to play SkipBo or card exactly one higher than current top card");
            }

            cards.Add(card);
        }
    }

    public bool CanPlayCard(Card card)
    {
        if (PileIsFull) return false;
        if (card.Value == Card.Wild) return true;
        return card.Value - CardsInPile == 1;
    }

    public new Card GetTopCard() => base.GetTopCard();

    public List<Card> ClearPile()
    {
        List<Card> cardsToReturn = [.. cards];
        cards.Clear();
        return cardsToReturn;
    }
}