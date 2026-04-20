namespace SkipBo.Core;

public class DiscardPile : Pile, IDrawable, IPeekable
{
    public new Card Draw() => base.Draw();
    public IReadOnlyList<Card> Cards => cards;
    public new Card GetTopCard() => base.GetTopCard();

    public void AddCard(Card card)
    {
        cards.Add(card);
    }

    public override string ToString()
    {
        var stack = new List<Card>(cards);
        stack.Reverse();
        return $"Top-to-bottom: {string.Join(", ", stack)}";
    }
}