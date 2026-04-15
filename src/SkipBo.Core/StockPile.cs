namespace SkipBo.Core;

public class StockPile : Pile, IDrawable
{
    public new Card Draw() => base.Draw();
    public bool PileIsEmpty => CardsInPile == 0;

    private Card GetTopCard()
    {
        if (CardsInPile == 0)
        {
            throw new InvalidOperationException("Pile is empty");
        }

        return cards[^1];
    }

    public int GetTopCardValue()
    {
        return GetTopCard().Value;
    }

    public StockPile(DrawPile drawPile, int stockPileSize)
    {
        for (int i = 0; i < stockPileSize; i++)
        {
            cards.Add(drawPile.Draw());
        }
    }

    public override string ToString()
    {
        return GetTopCardValue().ToString();
    }

}