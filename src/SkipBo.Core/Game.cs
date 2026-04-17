namespace SkipBo.Core;

public class Game
{
    private DrawPile DrawPile { get; init; }
    private Player[] Players { get; init; }
    private BuildPile[] BuildPiles { get; init; }

    private const int MIN_STOCK_PILE_COUNT = 1;
    private const int MAX_STOCK_PILE_COUNT = 30;


    private void TopUpPlayerHand(Player player)
    {
        while (player.Hand.CardsInHand < Hand.MAX_CARDS_IN_HAND)
        {
            Card card = DrawPile.Draw();
            player.Hand.AddCard(card);
        }
    }

    private List<int> GetValidBuildPileIndices(Card card)
    {
        return BuildPiles
            .Select((bp, i) => new { Value = bp.CardsInPile, Index = i })
            .Where(item => card.Value == Card.Wild || card.Value - item.Value == 1)
            .Select(item => item.Index)
            .ToList();
    }

    private Dictionary<Card, List<int>> HandCardPlayOptions(Player player)
    {
        Dictionary<Card, List<int>> options = new Dictionary<Card, List<int>>();

        foreach (Card handCard in player.Hand.Cards)
        {
            if (options.ContainsKey(handCard)) continue;

            List<int> validPileIndices = GetValidBuildPileIndices(handCard);

            if (validPileIndices.Count > 0)
            {
                options[handCard] = validPileIndices;
            }
        }
        return options;
    }

    private Dictionary<Card, List<int>> DiscardPilePlayOptions(Player player)
    {
        Dictionary<Card, List<int>> options = new Dictionary<Card, List<int>>();

        foreach (DiscardPile discardPile in player.DiscardPiles)
        {
            if (discardPile.CardsInPile == 0) continue;

            Card topCard = discardPile.GetTopCard();
            if (options.ContainsKey(topCard)) continue;

            List<int> validPileIndices = GetValidBuildPileIndices(topCard);

            if (validPileIndices.Count > 0)
            {
                options[topCard] = validPileIndices;
            }
        }
        return options;
    }

    private List<int> StockPilePlayOptions(Player player)
    {
        if (player.StockPile.PileIsEmpty) return [];
        return GetValidBuildPileIndices(player.StockPile.GetTopCard());
    }
    private void PlayersTurn(Player player)
    {
        TopUpPlayerHand(player);

        Dictionary<Card, List<int>> playableHandCards = HandCardPlayOptions(player);
        Dictionary<Card, List<int>> playableDiscardPileCards = DiscardPilePlayOptions(player);
        List<int> stockPileTopCardOptions = StockPilePlayOptions(player);
        bool wantsToPlay = true;

        while (
            (
                playableHandCards.Count +
                playableDiscardPileCards.Count +
                stockPileTopCardOptions.Count
            ) > 0 && wantsToPlay
        )
        {
            // play a card or purposefully don't

            if (player.StockPile.PileIsEmpty)
            {
                // player won
                return;
            }

            if (player.Hand.CardsInHand == 0)
            {
                TopUpPlayerHand(player);
                continue;
            }
        }

        // discard card 
    }

    public void StartGame()
    {
        while (true)
        {
            foreach (Player player in Players)
            {
                PlayersTurn(player);

                if (player.StockPile.PileIsEmpty)
                {
                    // player won
                    return;
                }
            }
        }
    }

    public Game(string[] names, int stockPileSize)
    {
        if (stockPileSize < MIN_STOCK_PILE_COUNT || stockPileSize > MAX_STOCK_PILE_COUNT)
        {
            throw new ArgumentOutOfRangeException($"Stock pile size must be between {MIN_STOCK_PILE_COUNT} and {MAX_STOCK_PILE_COUNT} (both inclusive)");
        }

        DrawPile = new DrawPile();
        BuildPiles = [new BuildPile(), new BuildPile(), new BuildPile(), new BuildPile()];
        Players = names.Select(n => new Player(n, new StockPile(DrawPile, stockPileSize))).ToArray();
    }
}