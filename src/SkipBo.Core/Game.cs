namespace SkipBo.Core;

public class Game
{
    private DrawPile DrawPile { get; init; }
    private Player[] Players { get; init; }
    private BuildPile[] BuildPiles { get; init; }


    private void TopUpPlayerHand(Player player)
    {
        while (player.Hand.CardsInHand < Hand.MAX_CARDS_IN_HAND)
        {
            Card card = DrawPile.Draw();
            player.Hand.AddCard(card);
        }
    }

    private bool CanPlayHandCard(Player player)
    {
        foreach (Card card in player.Hand.Cards)
        {
            if (card.Value == Card.Wild) return true;

            foreach (BuildPile buildPile in BuildPiles)
            {
                int topCardValue = buildPile.CardsInPile;
                if (card.Value - topCardValue == 1) return true;
            }
        }
        return false;

    }

    private bool CanPlayDiscardPileCard(Player player)
    {
        foreach (DiscardPile discardPile in player.DiscardPiles)
        {
            if (discardPile.CardsInPile == 0) continue;
            Card discardTopCard = discardPile.GetTopCard();
            if (discardTopCard.Value == Card.Wild) return true;

            foreach (BuildPile buildPile in BuildPiles)
            {
                int buildTopCardValue = buildPile.CardsInPile;
                if (discardTopCard.Value - buildTopCardValue == 1) return true;
            }
        }
        return false;
    }

    private bool PlayerCanPlayCard(Player player)
    {
        return CanPlayHandCard(player) || CanPlayDiscardPileCard(player);
    }

    private void PlayersTurn(Player player)
    {
        TopUpPlayerHand(player);

        while (PlayerCanPlayCard(player))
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
        DrawPile = new DrawPile();
        BuildPiles = [new BuildPile(), new BuildPile(), new BuildPile(), new BuildPile()];
        Players = names.Select(n => new Player(n, new StockPile(DrawPile, stockPileSize))).ToArray();
    }
}