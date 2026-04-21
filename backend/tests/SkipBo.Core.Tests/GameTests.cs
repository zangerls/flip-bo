namespace SkipBo.Core.Tests;

public class GameTests
{
    int stockPileSize = 20;
    string[] players = ["Player 1", "Player 2"];

    [Fact]
    public void PlayerTurnIndex_WhenGameStarts_IsFirstPlayersTurn()
    {
        Game game = new Game(players, stockPileSize);

        Assert.Equal(0, game.PlayerTurnIndex);
    }

    [Fact]
    public void PlayFromHand_WhenNotPlayersTurn_Throws()
    {
        Game game = new Game(players, stockPileSize);

        Assert.Throws<InvalidOperationException>(() => game.PlayFromHand(1, new Card(Card.Wild), 0));
    }
}