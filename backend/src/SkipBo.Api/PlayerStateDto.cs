record PlayerDiscardPileDto(int? TopCard, List<int> Cards);

record PlayerHandDto(List<int> Cards);

record PlayerStateDto(
    string Name,
    int StockPileSize,
    int? StockPileTopCard,
    PlayerDiscardPileDto[] PlayerDiscardPileDtos,
    PlayerHandDto PlayerHandDto,
    bool YourTurn,
    int SeatIndex
);