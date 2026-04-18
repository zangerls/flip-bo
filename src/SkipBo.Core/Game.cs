namespace SkipBo.Core;

using CardPlayOptions = Dictionary<Card, List<int>>;

public class Game
{
    private DrawPile DrawPile { get; init; }
    private Player[] Players { get; init; }
    private BuildPile[] BuildPiles { get; init; }
    private InactivePile InactivePile { get; init; }

    private const int MIN_STOCK_PILE_COUNT = 1;
    private const int MAX_STOCK_PILE_COUNT = 30;

    private void RestockDrawPile()
    {
        List<Card> cardsAlreadyPlayed = InactivePile.ClearPile();
        DrawPile.ShuffleCardsIntoPile(cardsAlreadyPlayed);
    }

    private void ResetBuildPile(BuildPile buildPile)
    {
        if (!buildPile.PileIsFull) throw new InvalidOperationException("Build pile is not full and should not be cleared");
        InactivePile.AddCardsToPile(buildPile.ClearPile());
    }

    private void TopUpPlayerHand(Player player)
    {
        while (player.Hand.CardsInHand < Hand.MAX_CARDS_IN_HAND)
        {
            if (DrawPile.CardsInPile == 0)
            {
                RestockDrawPile();
            }

            Card card = DrawPile.Draw();
            player.Hand.AddCard(card);
        }
    }

    private List<int> GetValidBuildPileIndices(Card card)
    {
        return BuildPiles
            .Select((bp, i) => new { Value = bp.CardsInPile, Index = i, bp.PileIsFull })
            .Where(item => (card.Value == Card.Wild || card.Value - item.Value == 1) && !item.PileIsFull)
            .Select(item => item.Index)
            .ToList();
    }

    private CardPlayOptions HandCardPlayOptions(Player player)
    {
        CardPlayOptions options = new CardPlayOptions();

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

    private CardPlayOptions DiscardPilePlayOptions(Player player)
    {
        CardPlayOptions options = new CardPlayOptions();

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

    private static void PlayHandCard(Hand hand, Card card, BuildPile buildPile)
        {
        if (!hand.CardIsInHand(card))
        {
            throw new InvalidOperationException("Card is not in hand");
        }

            hand.PlayCard(card);
        buildPile.AddCard(card);
    }

    private static void PlayDiscardPileCard(DiscardPile discardPile, BuildPile buildPile)
        {
        Card topCard = discardPile.Draw();
        buildPile.AddCard(topCard);
    }

    private static void PlayStockPileCard(StockPile stockPile, BuildPile buildPile)
    {
        Card topCard = stockPile.Draw();
        buildPile.AddCard(topCard);
        }

    private static void DiscardHandCard(Hand hand, Card card, DiscardPile discardPile)
    {
        hand.PlayCard(card);
        discardPile.AddCard(card);
    }

    private void PlayCard(Player player) { }
    private static bool PlayerCanPlay(CardPlayOptions handOpts, CardPlayOptions discardPileOpts, List<int> stockPileOpts)
    {
        return handOpts.Count + discardPileOpts.Count + stockPileOpts.Count > 0;
    }
    private void PlayersTurn(Player player)
    {
        TopUpPlayerHand(player);

        CardPlayOptions playableHandCards = HandCardPlayOptions(player);
        CardPlayOptions playableDiscardPileCards = DiscardPilePlayOptions(player);
        List<int> stockPileTopCardOptions = StockPilePlayOptions(player);

        bool canPlay = PlayerCanPlay(playableHandCards, playableDiscardPileCards, stockPileTopCardOptions);
        bool wantsToPlay = true;

        while (canPlay && wantsToPlay)
        {
            // play a card or purposefully don't
            PlayCard(player);
            Console.WriteLine("Press any key to end your turn");
            string? endTurn = Console.ReadLine();
            if (endTurn != null) wantsToPlay = false;


            if (player.StockPile.PileIsEmpty) return;

            if (player.Hand.CardsInHand == 0)
            {
                TopUpPlayerHand(player);
                continue;
            }

            playableHandCards = HandCardPlayOptions(player);
            playableDiscardPileCards = DiscardPilePlayOptions(player);
            stockPileTopCardOptions = StockPilePlayOptions(player);
            canPlay = PlayerCanPlay(playableHandCards, playableDiscardPileCards, stockPileTopCardOptions);
        }

        // discard card 
        DiscardCard(player);
    }

    public void StartGame()
    {
        while (true)
        {
            foreach (Player player in Players)
            {
                Console.WriteLine($"{player.Name}'s turn");
                PlayersTurn(player);

                if (player.StockPile.PileIsEmpty)
                {
                    Console.WriteLine($"{player.Name} won!");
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
        InactivePile = new InactivePile();
    }
}