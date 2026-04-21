record GameDiscardPileDto(int? TopCard);

record GamePlayerDto(string Name, int StockPileSize, int? StockPileTopCard, int HandSize, GameDiscardPileDto[] DiscardPileDtos);

record GameBuildPileDto(int size, int? TopCard);

record GameStateDto(
    GamePlayerDto[] PlayerDtos,
    int PlayerTurnIndex,
    GameBuildPileDto[] BuildPileDtos,
    int? WinnerIndex
);