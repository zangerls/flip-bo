using SkipBo.Core;

record DiscardPileDto(Card? TopCard);

record PlayerDto(string Name, int StockPileSize, Card? StockPileTopCard, int HandSize, DiscardPileDto[] DiscardPileDtos);

record BuildPileDto(Card? TopCard);

record GameStateDto(
    PlayerDto[] PlayerDtos,
    int PlayerTurnIndex,
    BuildPileDto[] BuildPileDtos
);