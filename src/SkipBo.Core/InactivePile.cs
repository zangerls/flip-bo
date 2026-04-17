namespace SkipBo.Core;

public class InactivePile : Pile
{
    public void AddCardsToPile(List<Card> incomingCards)
    {
        cards.AddRange(incomingCards);
    }
    public List<Card> ClearPile()
    {
        List<Card> cardsToReturn = [.. cards];
        cards.Clear();
        return cardsToReturn;
    }
}