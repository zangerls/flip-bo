namespace SkipBo.Core;

public class DiscardPile : Pile, IDrawable
{
    public new Card Draw() => base.Draw();
    public void AddCard(Card card)
    {
        cards.Add(card);
    }

    public override string ToString()
    {
        return string.Join(", ", cards);
    }

}