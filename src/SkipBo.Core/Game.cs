namespace SkipBo.Core;

using CardPlayOptions = Dictionary<Card, List<int>>;

public class Game
{
    private DrawPile DrawPile { get; init; }
    private Player[] Players { get; init; }
    private BuildPile[] BuildPiles { get; init; }
    private InactivePile InactivePile { get; init; }
    public int PlayerTurnIndex { get; private set; }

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

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            if (int.TryParse(Console.ReadLine(), out int result)) return result;
            Console.WriteLine("PLease enter a valid number.");
        }
    }

    private static Card ReadCard(string prompt)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            string? input = Console.ReadLine();
            if (input?.ToLower() == "skipbo") return new Card(Card.Wild);
            if (int.TryParse(input, out int result)) return new Card(result);
            Console.WriteLine("Please enter a valid card (int or 'skipbo').");
        }
    }

    private static string ReadSource(List<int> stockOpts, CardPlayOptions handOpts, Dictionary<int, List<int>> discardOpts)
    {
        var valid = new HashSet<string> { "x" };
        if (stockOpts.Count > 0) valid.Add("s");
        if (handOpts.Count > 0) valid.Add("h");
        if (discardOpts.Count > 0) valid.Add("d");

        while (true)
        {
            string? input = Console.ReadLine();
            if (input == null) continue;
            string source = input.ToLower();
            if (valid.Contains(source)) return source;
            Console.WriteLine($"Please enter one of: {string.Join(", ", valid.Select(v => v.ToUpper()))}.");
        }
    }

    private static void PrintPlayOptions(Player player, List<int> stockOpts, CardPlayOptions handOpts, Dictionary<int, List<int>> discardOpts)
    {
        Console.WriteLine("What do you want to play?");
        if (stockOpts.Count > 0)
            Console.WriteLine($"(S)tock - {player.StockPile.GetTopCard()}, build piles: {string.Join(", ", stockOpts)}");
        if (handOpts.Count > 0)
            Console.WriteLine($"(H)and - {string.Join(" | ", handOpts.Select(o => $"{o.Key} -> build pile {string.Join("/", o.Value)}"))}");
        if (discardOpts.Count > 0)
            Console.WriteLine($"(D)iscard - {string.Join(" | ", discardOpts.Select(o => $"pile ({o.Key}): {player.DiscardPiles[o.Key].GetTopCard()} -> build pile {string.Join("/", o.Value)}"))}");
        Console.WriteLine("(X) - end turn");
    }

    private void PlayerMove(Player player, List<int> stockPileOpts, CardPlayOptions handOpts, Dictionary<int, List<int>> discardPileOpts, ref bool wantsToPlay)
    {
        PrintPlayOptions(player, stockPileOpts, handOpts, discardPileOpts);

        string source = ReadSource(stockPileOpts, handOpts, discardPileOpts);

        if (source == "x")
        {
            wantsToPlay = false;
            return;
        }

        switch (source)
        {
            case "s":
                {
                    int buildPileIndex = ReadInt($"Pick a build pile ({string.Join(", ", stockPileOpts)}):");
                    PlayStockPileCard(player.StockPile, BuildPiles[buildPileIndex]);
                    break;
                }
            case "h":
                {
                    Card card = ReadCard($"Pick a hand card ({string.Join(", ", handOpts.Select(o => o.Key.ToString()))}):");
                    List<int> validBuildPiles = handOpts.GetValueOrDefault(card) ?? [];
                    int buildPileIndex = ReadInt($"Pick a build pile ({string.Join(", ", validBuildPiles)}):");
                    PlayHandCard(player.Hand, card, BuildPiles[buildPileIndex]);
                    break;
                }
            case "d":
                {
                    int discardPileIndex = ReadInt($"Pick a discard pile ({string.Join(", ", discardPileOpts.Select(o => $"({o.Key}): {player.DiscardPiles[o.Key].GetTopCard()}"))}):");
                    List<int> validBuildPiles = discardPileOpts.GetValueOrDefault(discardPileIndex) ?? [];
                    int buildPileIndex = ReadInt($"Pick a build pile ({string.Join(", ", validBuildPiles)}):");
                    PlayDiscardPileCard(player.DiscardPiles[discardPileIndex], BuildPiles[buildPileIndex]);
                    break;
                }
        }

        foreach (BuildPile buildPile in BuildPiles)
        {
            if (buildPile.PileIsFull) ResetBuildPile(buildPile);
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

        Card cardToDiscard = ReadCard($"Discard a card ({string.Join(", ", player.Hand.Cards)}):");
        int discardPileIndex = ReadInt($"To which discard pile? ({string.Join(" | ", player.DiscardPiles.Select((dp, i) => $"({i}): {(dp.CardsInPile > 0 ? dp.GetTopCard() : "Empty")}"))}):");
        DiscardHandCard(player.Hand, cardToDiscard, player.DiscardPiles[discardPileIndex]);
    }

    public void StartGame()
    {
        while (true)
        {
            for (int i = 0; i < Players.Length; i++)
            {
                PlayerTurnIndex = i;
                Player player = Players[i];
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

        foreach (Player player in Players)
        {
            TopUpPlayerHand(player);
        }
    }

    public record GameState(Player[] Players, BuildPile[] BuildPiles, int CurrentPlayerIndex);

    public GameState GetGameState()
    {
        return new GameState(Players, BuildPiles, PlayerTurnIndex);
    }

    public Player GetPlayerByIndex(int index)
    {
        if (index < 0 || index >= Players.Length)
        {
            throw new ArgumentOutOfRangeException($"Index out of range for players");
        }
        return Players[index];
    }
}