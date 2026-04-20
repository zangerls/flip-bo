namespace SkipBo.Core;

public class StockPile : Pile, IDrawable, IPeekable
{
    public const int MIN_STOCK_PILE_COUNT = 1;
    public const int MAX_STOCK_PILE_COUNT = 30;
    public new Card Draw() => base.Draw();
    public bool PileIsEmpty => CardsInPile == 0;

    public new Card GetTopCard() => base.GetTopCard();


    public StockPile(DrawPile drawPile, int stockPileSize)
    {
        for (int i = 0; i < stockPileSize; i++)
        {
            cards.Add(drawPile.Draw());
        }
    }

    public override string ToString()
    {
        return GetTopCard().Value.ToString();
    }

}