namespace SkipBo.Core;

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

    private Card PickCardFromHand(Hand hand)
    {
        if (hand.CardsInHand == 0)
        {
            throw new InvalidOperationException("No cards in hand");
        }

        Console.WriteLine("Pick a card from your hand");
        Console.WriteLine(string.Join(", ", hand.Cards));
        string? input = Console.ReadLine();

        if (input == null)
        {
            Console.WriteLine("Please enter a card from your hand");
            return PickCardFromHand(hand);
        }

        if (int.TryParse(input, out int cardValue))
        {
            Card card;
            try
            {
                card = new Card(cardValue);

            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.WriteLine(e.Message);
                return PickCardFromHand(hand);
            }

            if (!hand.CardIsInHand(card))
            {
                Console.WriteLine("You don't have that card");
                return PickCardFromHand(hand);
            }
            hand.PlayCard(card);
            return card;
        }

        Console.WriteLine("Please enter a valid integer");
        return PickCardFromHand(hand);
    }

    private int PickDiscardPile()
    {
        Console.WriteLine("Pick a discard pile (1-4)");

        string? input = Console.ReadLine();
        if (input == null)
        {
            Console.WriteLine("Please enter a number");
            return PickDiscardPile();
        }

        if (int.TryParse(input, out int index))
        {
            if (index < 1 || index > 4)
            {
                Console.WriteLine("Pick a number between 1 and 4");
                return PickDiscardPile();
            }
            return index - 1;
        }

        Console.WriteLine("Enter a valid number");
        return PickDiscardPile();
    }
    private void DiscardCard(Player player)
    {
        if (player.Hand.CardsInHand == 0)
        {
            throw new InvalidOperationException("No cards in hand");
        }

        Console.WriteLine($"What card do you want to discard?");
        Card discardedCard = PickCardFromHand(player.Hand);

        Console.WriteLine("What discard pile do you want to play it on?");
        int discardPileIndex = PickDiscardPile();

        player.DiscardPiles[discardPileIndex].AddCard(discardedCard);
    }

    private void PlayCard(Player player)
    {
        Console.WriteLine("Build piles you can play your stock pile top card on:");
        Console.WriteLine(string.Join(", ", StockPilePlayOptions(player)));

        Console.WriteLine("Cards you can play from your hand:");
        Console.WriteLine(string.Join(", ", HandCardPlayOptions(player).Select(item => $"Card {item.Key} on build piles {string.Join(", ", item.Value)}")));

        Console.WriteLine("Cards you can play from your discard piles:");
        Console.WriteLine(string.Join(", ", DiscardPilePlayOptions(player).Select(item => $"Card {item.Key} on build piles {string.Join(", ", item.Value)}")));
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