namespace SkipBo.Core;

public class DiscardPile : Pile
{
    public void AddCard(Card card)
    {
        cards.Add(card);
    }
}