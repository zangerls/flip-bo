namespace SkipBo.Core;

public class Game
{
    private DrawPile DrawPile { get; init; }
    private Player[] Players { get; init; }
    private BuildPile[] BuildPiles { get; init; }
    private InactivePile InactivePile { get; init; }
    public int PlayerTurnIndex { get; private set; }
    public int? WinnerIndex { get; private set; }
    public int PlayerCount => Players.Length;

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

    private void TopUpPlayerHand(int playerIndex)
    {
        Player player = Players[playerIndex];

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
        Card topCardPeek = discardPile.GetTopCard();

        if (!buildPile.CanPlayCard(topCardPeek))
        {
            throw new InvalidOperationException($"Cannot play discard pile card {topCardPeek} on build pile showing {buildPile.GetTopCard()}");
        }

        Card topCard = discardPile.Draw();
        buildPile.AddCard(topCard);
    }

    private static void PlayStockPileCard(StockPile stockPile, BuildPile buildPile)
    {
        if (stockPile.CardsInPile == 0)
        {
            throw new InvalidOperationException("Stock pile is empty");
        }
        Card topCardPeek = stockPile.GetTopCard();

        if (!buildPile.CanPlayCard(topCardPeek))
        {
            throw new InvalidOperationException($"Cannot play {topCardPeek} from stock pile on build pile showing {buildPile.GetTopCard()}");
        }

        Card topCard = stockPile.Draw();
        buildPile.AddCard(topCard);
    }

    private static void DiscardHandCard(Hand hand, Card card, DiscardPile discardPile)
    {
        hand.PlayCard(card);
        discardPile.AddCard(card);
    }

    private void ValidateTurn(int playerIndex)
    {
        if (playerIndex != PlayerTurnIndex)
        {
            throw new InvalidOperationException("Not this player's turn");
        }
    }

    private void CheckAndResetFullBuildPiles()
    {
        foreach (BuildPile buildPile in BuildPiles)
        {
            if (buildPile.PileIsFull)
            {
                ResetBuildPile(buildPile);
            }
        }
    }

    private void CheckAndSetWinCondition(int playerIndex)
    {
        if (Players[playerIndex].StockPile.PileIsEmpty)
        {
            WinnerIndex = playerIndex;
        }
    }

    public void PlayFromHand(int playerIndex, Card card, int buildPileIndex)
    {
        ValidateTurn(playerIndex);
        PlayHandCard(Players[playerIndex].Hand, card, BuildPiles[buildPileIndex]);
        CheckAndResetFullBuildPiles();
        if (Players[playerIndex].Hand.CardsInHand == 0) TopUpPlayerHand(playerIndex);
    }

    public void PlayFromStock(int playerIndex, int buildPileIndex)
    {
        ValidateTurn(playerIndex);
        PlayStockPileCard(Players[playerIndex].StockPile, BuildPiles[buildPileIndex]);
        CheckAndResetFullBuildPiles();
        CheckAndSetWinCondition(playerIndex);
    }

    public void PlayFromDiscard(int playerIndex, int discardPileIndex, int buildPileIndex)
    {
        ValidateTurn(playerIndex);
        PlayDiscardPileCard(Players[playerIndex].DiscardPiles[discardPileIndex], BuildPiles[buildPileIndex]);
        CheckAndResetFullBuildPiles();
    }

    public void Discard(int playerIndex, Card card, int discardPileIndex)
    {
        ValidateTurn(playerIndex);

        if (Players[playerIndex].Hand.CardsInHand == 0)
        {
            throw new InvalidOperationException("No cards in hand to discard");
        }

        DiscardHandCard(Players[playerIndex].Hand, card, Players[playerIndex].DiscardPiles[discardPileIndex]);
        AdvanceTurn();
    }

    private void AdvanceTurn()
    {
        PlayerTurnIndex = (PlayerTurnIndex + 1) % Players.Length;
        TopUpPlayerHand(PlayerTurnIndex); // this is the next player now
    }

    public Game(string[] names, int stockPileSize)
    {
        if (names.Length == 0) throw new ArgumentOutOfRangeException("Number of players must be between 1 and 4");
        DrawPile = new DrawPile();
        BuildPiles = [new BuildPile(), new BuildPile(), new BuildPile(), new BuildPile()];
        Players = names.Select(n => new Player(n, new StockPile(DrawPile, stockPileSize))).ToArray();
        InactivePile = new InactivePile();

        for (int i = 0; i < Players.Length; i++)
        {
            TopUpPlayerHand(i);
        }
    }

    public record GameState(Player[] Players, BuildPile[] BuildPiles, int CurrentPlayerIndex, int? WinnerIndex);

    public GameState GetGameState()
    {
        return new GameState(Players, BuildPiles, PlayerTurnIndex, WinnerIndex);
    }

    public void SetPlayerName(int index, string name)
    {
        if (index < 0 || index >= Players.Length)
            throw new ArgumentOutOfRangeException(index.ToString());
        Players[index].Name = name;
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