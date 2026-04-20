namespace SkipBo.Core;

using CardPlayOptions = Dictionary<Card, List<int>>;

public class Game
{
    private DrawPile DrawPile { get; init; }
    private Player[] Players { get; init; }
    private BuildPile[] BuildPiles { get; init; }
    private InactivePile InactivePile { get; init; }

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
            .Select((bp, i) => new { BuildPile = bp, Index = i })
            .Where(item => item.BuildPile.CanPlayCard(card))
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

    private Dictionary<int, List<int>> DiscardPilePlayOptions(Player player)
    {
        Dictionary<int, List<int>> options = new();

        for (int i = 0; i < player.DiscardPiles.Length; i++)
        {
            DiscardPile discardPile = player.DiscardPiles[i];
            if (discardPile.CardsInPile == 0) continue;

            Card topCard = discardPile.GetTopCard();

            List<int> validPileIndices = GetValidBuildPileIndices(topCard);

            if (validPileIndices.Count > 0)
            {
                options[i] = validPileIndices;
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

        if (!buildPile.CanPlayCard(card))
        {
            throw new InvalidOperationException($"Cannot play hand card {card} on build pile showing {buildPile.GetTopCard()}");
        }

        hand.PlayCard(card);
        buildPile.AddCard(card);
    }

    private static void PlayDiscardPileCard(DiscardPile discardPile, BuildPile buildPile)
    {
        if (discardPile.CardsInPile == 0)
        {
            throw new InvalidOperationException("Discard pile is empty");
        }
        Card topCard = discardPile.Draw();

        if (!buildPile.CanPlayCard(topCard))
        {
            throw new InvalidOperationException($"Cannot play discard pile card {topCard} on build pile showing {buildPile.GetTopCard()}");
        }

        buildPile.AddCard(topCard);
    }

    private static void PlayStockPileCard(StockPile stockPile, BuildPile buildPile)
    {
        if (stockPile.CardsInPile == 0)
        {
            throw new InvalidOperationException("Stock pile is empty");
        }
        Card topCard = stockPile.Draw();

        if (!buildPile.CanPlayCard(topCard))
        {
            throw new InvalidOperationException($"Cannot play {topCard} from stock pile on build pile showing {buildPile.GetTopCard()}");
        }

        buildPile.AddCard(topCard);
    }

    private static void DiscardHandCard(Hand hand, Card card, DiscardPile discardPile)
    {
        hand.PlayCard(card);
        discardPile.AddCard(card);
    }

    private static bool PlayerCanPlay(CardPlayOptions handOpts, Dictionary<int, List<int>> discardPileOpts, List<int> stockPileOpts)
    {
        return handOpts.Count + discardPileOpts.Count + stockPileOpts.Count > 0;
    }

    private Card tryReadCardInput()
    {
        string? input = Console.ReadLine();

        if (input == null)
        {
            Console.WriteLine("Card cannot be null");
            return tryReadCardInput();
        }
        if (input.ToLower() == "skipbo") return new Card(Card.Wild);

        if (int.TryParse(input, out int result))
        {
            return new Card(result);
        }

        Console.WriteLine("Enter a valid card");
        return tryReadCardInput();
    }

    private void PlayerMove(Player player, List<int> stockPileOpts, CardPlayOptions handOpts, Dictionary<int, List<int>> discardPileOpts, ref bool wantsToPlay)
    {
        Console.WriteLine("What card do you want to play?");

        if (stockPileOpts.Count > 0)
        {
            Console.WriteLine($"--(S)tock pile-- Top Card: {player.StockPile.GetTopCard()}, Available build pile indices: {string.Join(", ", stockPileOpts)}");
        }

        if (handOpts.Count > 0)
        {
            Console.WriteLine($"--(H)and-- {string.Join(" || ", handOpts.Select(item => $"{item.Key} on build pile {string.Join(", ", item.Value)}"))}");
        }

        if (discardPileOpts.Count > 0)
        {
            Console.WriteLine($"--(D)iscard piles-- {string.Join(" || ", discardPileOpts.Select((item) => $"{player.DiscardPiles[item.Key].GetTopCard()} from pile ({item.Key}) on build pile {string.Join(", ", item.Value)}"))}");
        }

        Console.WriteLine("(X) Skip turn");

        string cardSourceInput = "";
        while (cardSourceInput == "")
        {
            string? input = Console.ReadLine();
            if (input == null) continue;
            cardSourceInput = input.ToLower();
        }

        if (cardSourceInput == "x")
        {
            wantsToPlay = false;
        }
        else
        {
            switch (cardSourceInput)
            {
                case "s":
                    Console.WriteLine($"Pick the stock pile: {string.Join(", ", stockPileOpts)}");
                    string? buildPileInput = Console.ReadLine();
                    int buildPileIndex = int.Parse(buildPileInput);

                    PlayStockPileCard(player.StockPile, BuildPiles[buildPileIndex]);
                    break;
                case "h":
                    Console.WriteLine($"Pick a hand card: {string.Join(" || ", handOpts.Select(item => $"{item.Key} on build pile {string.Join(", ", item.Value)}"))}");
                    Card handCardToPlay = tryReadCardInput();

                    Console.WriteLine($"Pick a stock pile: {string.Join(", ", handOpts.Where(item => item.Key == handCardToPlay).Select(item => string.Join(", ", item.Value)))}");
                    buildPileInput = Console.ReadLine();
                    buildPileIndex = int.Parse(buildPileInput);

                    PlayHandCard(player.Hand, handCardToPlay, BuildPiles[buildPileIndex]);
                    break;
                case "d":
                    Console.WriteLine($"Pick a discard pile: {string.Join(" || ", discardPileOpts.Select(item => $"{player.DiscardPiles[item.Key].GetTopCard()} from discard pile ({item.Key})"))}");
                    string? discardPileInput = Console.ReadLine();
                    int discardPileIndex = int.Parse(discardPileInput);

                    Console.WriteLine($"Pick a stock pile: {string.Join(", ", discardPileOpts.Where(item => item.Key == discardPileIndex).Select(item => string.Join(", ", item.Value)))}");
                    buildPileInput = Console.ReadLine();
                    buildPileIndex = int.Parse(buildPileInput);

                    PlayDiscardPileCard(player.DiscardPiles[discardPileIndex], BuildPiles[buildPileIndex]);
                    break;
                default:
                    throw new ArgumentOutOfRangeException("Enter one of S/s, H/h, D/d or X/x");
            }

            foreach (BuildPile buildPile in BuildPiles)
            {
                if (buildPile.PileIsFull)
                {
                    ResetBuildPile(buildPile);
                }
            }
        }
    }

    private void PlayersTurn(Player player)
    {
        TopUpPlayerHand(player);

        CardPlayOptions playableHandCards = HandCardPlayOptions(player);
        Dictionary<int, List<int>> playableDiscardPileCards = DiscardPilePlayOptions(player);
        List<int> playableStockPileCards = StockPilePlayOptions(player);

        bool canPlay = PlayerCanPlay(playableHandCards, playableDiscardPileCards, playableStockPileCards);
        bool wantsToPlay = true;

        while (canPlay && wantsToPlay && !player.StockPile.PileIsEmpty)
        {
            PlayerMove(player, playableStockPileCards, playableHandCards, playableDiscardPileCards, ref wantsToPlay);

            if (player.StockPile.PileIsEmpty) return;

            if (player.Hand.CardsInHand == 0)
            {
                TopUpPlayerHand(player);
                continue;
            }

            playableHandCards = HandCardPlayOptions(player);
            playableDiscardPileCards = DiscardPilePlayOptions(player);
            playableStockPileCards = StockPilePlayOptions(player);
            canPlay = PlayerCanPlay(playableHandCards, playableDiscardPileCards, playableStockPileCards);
        }

        Console.WriteLine("What card do you want to discard?");
        Console.WriteLine(string.Join(", ", player.Hand.Cards));

        string? discardCardInput = Console.ReadLine();
        int discardCardValue = int.Parse(discardCardInput);

        Console.WriteLine("On what discard pile?");
        Console.WriteLine(string.Join("-", player.DiscardPiles.Select((dp, i) => $"Pile ({i}): {(dp.CardsInPile > 0 ? dp.GetTopCard() : "Empty")}")));

        string? discardPileInput = Console.ReadLine();
        int discardPileIndex = int.Parse(discardPileInput);

        DiscardHandCard(player.Hand, new Card(discardCardValue), player.DiscardPiles[discardPileIndex]);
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
        if (stockPileSize < StockPile.MIN_STOCK_PILE_COUNT || stockPileSize > StockPile.MAX_STOCK_PILE_COUNT)
        {
            throw new ArgumentOutOfRangeException($"Stock pile size must be between {StockPile.MIN_STOCK_PILE_COUNT} and {StockPile.MAX_STOCK_PILE_COUNT} (both inclusive)");
        }

        DrawPile = new DrawPile();
        BuildPiles = [new BuildPile(), new BuildPile(), new BuildPile(), new BuildPile()];
        Players = names.Select(n => new Player(n, new StockPile(DrawPile, stockPileSize))).ToArray();
        InactivePile = new InactivePile();
    }
}