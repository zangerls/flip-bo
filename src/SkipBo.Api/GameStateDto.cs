using SkipBo.Core;

record GameDiscardPileDto(Card? TopCard);

record GamePlayerDto(string Name, int StockPileSize, Card? StockPileTopCard, int HandSize, GameDiscardPileDto[] DiscardPileDtos);

record GameBuildPileDto(Card? TopCard);

record GameStateDto(
    GamePlayerDto[] PlayerDtos,
    int PlayerTurnIndex,
    GameBuildPileDto[] BuildPileDtos
);